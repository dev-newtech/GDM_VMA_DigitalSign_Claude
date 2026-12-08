using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using OpenXmlPowerTools;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ngdm.App.OpenXmlTools
{
    public class NeoOpenXmlUtils
    {
        /// <summary>
        /// Regex used to parse MERGEFIELDs in the provided document.
        /// </summary>
        private static readonly Regex instructionRegEx =
            new Regex(
                        @"^[\s]*MERGEFIELD[\s]+(?<name>[#\w]*){1}               # This retrieves the field's name (Named Capture Group -> name)
                            [\s]*(\\\*[\s]+(?<Format>[\w]*){1})?                # Retrieves field's format flag (Named Capture Group -> Format)
                            [\s]*(\\b[\s]+[""]?(?<PreText>[^\\]*){1})?         # Retrieves text to display before field data (Named Capture Group -> PreText)
                                                                                # Retrieves text to display after field data (Named Capture Group -> PostText)
                            [\s]*(\\f[\s]+[""]?(?<PostText>[^\\]*){1})?",
                        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace | RegexOptions.Singleline);

        public static bool MailMergeDoc(Dictionary<string, string> lstChampsFusion,
              string templateFileName, string targetFileName)
        {
            try
            {

                // Don't continue if the template file name is not found 
                if (!File.Exists(templateFileName))
                {
                    throw new Exception(message: "TemplateFileName (" + templateFileName + ") does not exist");
                }

                // If the file is a DOTX file convert it to docx
                if (Path.GetExtension(templateFileName).ToLower() == ".dotx")
                {
                    return ConvertTemplate(templateFileName, targetFileName);
                }

                // Make a copy of the Word Document to the targetFileName 
                if (File.Exists(targetFileName))
                {
                    File.Delete(targetFileName);
                }
                File.Copy(templateFileName, targetFileName);

                using (WordprocessingDocument docGenerated = WordprocessingDocument.Open(targetFileName, true))
                {
                    // process FieldCodes in body
                    List<FieldCode> fieldCodes = docGenerated.MainDocumentPart.RootElement.Descendants<FieldCode>().ToList();
                    ReplaceRuns(fieldCodes, lstChampsFusion,
                        docGenerated.MainDocumentPart.Document.Descendants<Run>(), removeEmptyFields: false);

                    // process FieldCodes in header
                    foreach (HeaderPart hpart in docGenerated.MainDocumentPart.HeaderParts)
                    {
                        List<FieldCode> fieldCodesHeader = hpart.Header.Descendants<FieldCode>().ToList();
                        ReplaceRuns(fieldCodesHeader, lstChampsFusion,
                            hpart.Header.Descendants<Run>(), removeEmptyFields: false);
                    }

                    // process FieldCodes in footer
                    foreach (FooterPart fpart in docGenerated.MainDocumentPart.FooterParts)
                    {
                        List<FieldCode> fieldCodesHeader = fpart.Footer.Descendants<FieldCode>().ToList();
                        ReplaceRuns(fieldCodesHeader, lstChampsFusion,
                            fpart.Footer.Descendants<Run>(), removeEmptyFields: false);
                    }



                    // next : process SimpleFields in the main document
                    FillWordSimpleFieldsInElement(lstChampsFusion, docGenerated.MainDocumentPart.Document);

                    // process SimpleFields header(s)
                    foreach (HeaderPart hpart in docGenerated.MainDocumentPart.HeaderParts)
                    {
                        FillWordSimpleFieldsInElement(lstChampsFusion, hpart.Header);
                        hpart.Header.Save();    // save header back in package
                    }

                    // process SimpleFields footer(s)
                    foreach (FooterPart fpart in docGenerated.MainDocumentPart.FooterParts)
                    {
                        FillWordSimpleFieldsInElement(lstChampsFusion, fpart.Footer);
                        fpart.Footer.Save();    // save footer back in package
                    }

                    // If the Document has settings remove them so the end user doesn't get prompted
                    // to use the data source 
                    DocumentSettingsPart settingsPart = docGenerated.MainDocumentPart.GetPartsOfType<DocumentSettingsPart>().First();
                    var oxeSettings = settingsPart.Settings.Where(a => a.LocalName == "mailMerge").FirstOrDefault();
                    if (oxeSettings != null)
                    {
                        settingsPart.Settings.RemoveChild(oxeSettings);
                        settingsPart.Settings.Save();
                    }
                    docGenerated.MainDocumentPart.Document.Save();
                }

                return true;
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                return false;
            }
        }


        private static void ReplaceRuns(List<FieldCode> fieldCodes, Dictionary<string, string> lstChampsFusion,
            IEnumerable<Run> lstRun, bool removeEmptyFields = true)
        {
            string fieldDelimeter = "MERGEFIELD";
            foreach (FieldCode field in fieldCodes)
            {
                if (field.Text.IndexOf(fieldDelimeter) == -1)
                    continue;

                var fieldNameStart = field.Text.LastIndexOf(fieldDelimeter, System.StringComparison.Ordinal);
                var fieldname = field.Text.Substring(fieldNameStart + fieldDelimeter.Length).Trim();
                var fieldnameEscaped = fieldname.Replace("\"", "");

                string fieldValue = "";

                if (lstChampsFusion.ContainsKey(fieldname) || lstChampsFusion.ContainsKey(fieldnameEscaped))
                {
                    if (lstChampsFusion.ContainsKey(fieldname))
                    {
                        fieldValue = lstChampsFusion[fieldname];
                    }
                    else if (lstChampsFusion.ContainsKey(fieldnameEscaped))
                    {
                        fieldValue = lstChampsFusion[fieldnameEscaped];
                    }
                }
                // Go through all of the Run elements and replace the Text Elements Text Property 
                foreach (Run run in lstRun)
                {
                    foreach (Text txtFromRun in run.Descendants<Text>().Where(a => a.Text == "«" + fieldname + "»"))
                    {
                        if (fieldValue == "" && removeEmptyFields)
                            txtFromRun.Remove();
                        else
                            txtFromRun.Text = fieldValue;
                    }
                    foreach (Text txtFromRun in run.Descendants<Text>().Where(a => a.Text == "«" + fieldnameEscaped + "»"))
                    {
                        if (fieldValue == "" && removeEmptyFields)
                            txtFromRun.Remove();
                        else
                            txtFromRun.Text = fieldValue;
                    }

                }

            }
        }

        /// <summary>
        /// Convertit une template word .dotx en .docx
        /// </summary>
        /// <param name="templateFileName"></param>
        /// <param name="targetFileName"></param>
        /// <returns></returns>
        private static bool ConvertTemplate(string templateFileName, string targetFileName)
        {
            try
            {
                MemoryStream msFile = null;
                using (Stream sTemplate = File.Open(templateFileName, FileMode.Open, FileAccess.Read))
                {
                    using (msFile = new MemoryStream((int)sTemplate.Length))
                    {
                        sTemplate.CopyTo(msFile);
                        msFile.Position = 0L;
                        using (WordprocessingDocument wpdFile = WordprocessingDocument.Open(msFile, true))
                        {
                            wpdFile.ChangeDocumentType(DocumentFormat.OpenXml.WordprocessingDocumentType.Document);
                            MainDocumentPart docPart = wpdFile.MainDocumentPart;
                            docPart.AddExternalRelationship("http://schemas.openxmlformats.org/officeDocument/2006/relationships/attachedTemplate"
                                , new Uri(templateFileName, UriKind.RelativeOrAbsolute));
                            docPart.Document.Save();
                        }
                        // Flush the MemoryStream to the file
                        File.WriteAllBytes(targetFileName, msFile.ToArray());
                        msFile.Close();
                        msFile.Dispose();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Fills all the <see cref="SimpleFields"/> that are found in a given <see cref="OpenXmlElement"/>.
        /// </summary>
        /// <param name="values">The values to insert; keys should match the placeholder names, values are the data to insert.</param>
        /// <param name="element">The document element taht will contain the new values.</param>
        internal static void FillWordSimpleFieldsInElement(Dictionary<string, string> values,
            OpenXmlElement element)
        {
            string[] switches;
            string[] options;
            string[] formattedText;

            Dictionary<SimpleField, string[]> emptyfields = new Dictionary<SimpleField, string[]>();

            // First pass: fill in data, but do not delete empty fields.  Deletions silently break the loop.
            var list = element.Descendants<SimpleField>().ToArray();
            foreach (var field in list)
            {
                string fieldname = GetFieldNameWithOptions(field, out switches, out options);
                if (!string.IsNullOrEmpty(fieldname))
                {
                    if (values.ContainsKey(fieldname)
                        && !string.IsNullOrEmpty(values[fieldname]))
                    {
                        formattedText = ApplyFormatting(options[0], values[fieldname], options[1], options[2]);

                        // Prepend any text specified to appear before the data in the MergeField
                        if (!string.IsNullOrEmpty(options[1]))
                        {
                            field.Parent.InsertBeforeSelf<Paragraph>(GetPreOrPostParagraphToInsert(formattedText[1], field));
                        }

                        // Append any text specified to appear after the data in the MergeField
                        if (!string.IsNullOrEmpty(options[2]))
                        {
                            field.Parent.InsertAfterSelf<Paragraph>(GetPreOrPostParagraphToInsert(formattedText[2], field));
                        }

                        // replace mergefield with text
                        field.Parent.ReplaceChild<SimpleField>(GetRunElementForText(formattedText[0], field), field);
                    }
                    else
                    {
                        // keep track of unknown or empty fields
                        emptyfields[field] = switches;
                    }
                }
            }

            // second pass : clear empty fields
            foreach (KeyValuePair<SimpleField, string[]> kvp in emptyfields)
            {
                // if field is unknown or empty: execute switches and remove it from document !
                ExecuteSwitches(kvp.Key, kvp.Value);
                kvp.Key.Remove();
            }
        }
        /// <summary>
        /// Creates a paragraph to house text that should appear before or after the MergeField.
        /// </summary>
        /// <param name="text">The text to display.</param>
        /// <param name="fieldToMimic">The MergeField that will have its properties mimiced.</param>
        /// <returns>An OpenXml Paragraph ready to insert.</returns>
        internal static Paragraph GetPreOrPostParagraphToInsert(string text, SimpleField fieldToMimic)
        {
            Run runToInsert = GetRunElementForText(text, fieldToMimic);
            Paragraph paragraphToInsert = new Paragraph();
            paragraphToInsert.Append(runToInsert);

            return paragraphToInsert;
        }
        /// <summary>
        /// Returns a <see cref="Run"/>-openxml element for the given text.
        /// Specific about this run-element is that it can describe multiple-line and tabbed-text.
        /// The <see cref="SimpleField"/> placeholder can be provided too, to allow duplicating the formatting.
        /// </summary>
        /// <param name="text">The text to be inserted.</param>
        /// <param name="placeHolder">The placeholder where the text will be inserted.</param>
        /// <returns>A new <see cref="Run"/>-openxml element containing the specified text.</returns>
        internal static Run GetRunElementForText(string text, SimpleField placeHolder)
        {
            string rpr = null;
            if (placeHolder != null)
            {
                foreach (RunProperties placeholderrpr in placeHolder.Descendants<RunProperties>())
                {
                    rpr = placeholderrpr.OuterXml;
                    break;  // break at first
                }
            }

            Run r = new Run();
            if (!string.IsNullOrEmpty(rpr))
            {
                r.Append(new RunProperties(rpr));
            }

            if (!string.IsNullOrEmpty(text))
            {
                // first process line breaks
                string[] split = text.Split(new string[] { "\n" }, StringSplitOptions.None);
                bool first = true;
                foreach (string s in split)
                {
                    if (!first)
                    {
                        r.Append(new Break());
                    }

                    first = false;

                    // then process tabs
                    bool firsttab = true;
                    string[] tabsplit = s.Split(new string[] { "\t" }, StringSplitOptions.None);
                    foreach (string tabtext in tabsplit)
                    {
                        if (!firsttab)
                        {
                            r.Append(new TabChar());
                        }

                        r.Append(new Text(tabtext));
                        firsttab = false;
                    }
                }
            }

            return r;
        }
        /// <summary>
        /// Applies any formatting specified to the pre and post text as 
        /// well as to fieldValue.
        /// </summary>
        /// <param name="format">The format flag to apply.</param>
        /// <param name="fieldValue">The data value being inserted.</param>
        /// <param name="preText">The text to appear before fieldValue, if any.</param>
        /// <param name="postText">The text to appear after fieldValue, if any.</param>
        /// <returns>The formatted text; [0] = fieldValue, [1] = preText, [2] = postText.</returns>
        /// <exception cref="">Throw if fieldValue, preText, or postText are null.</exception>
        internal static string[] ApplyFormatting(string format, string fieldValue, string preText, string postText)
        {
            string[] valuesToReturn = new string[3];

            if ("UPPER".Equals(format))
            {
                // Convert everything to uppercase.
                valuesToReturn[0] = fieldValue.ToUpper(CultureInfo.CurrentCulture);
                valuesToReturn[1] = preText.ToUpper(CultureInfo.CurrentCulture);
                valuesToReturn[2] = postText.ToUpper(CultureInfo.CurrentCulture);
            }
            else if ("LOWER".Equals(format))
            {
                // Convert everything to lowercase.
                valuesToReturn[0] = fieldValue.ToLower(CultureInfo.CurrentCulture);
                valuesToReturn[1] = preText.ToLower(CultureInfo.CurrentCulture);
                valuesToReturn[2] = postText.ToLower(CultureInfo.CurrentCulture);
            }
            else if ("FirstCap".Equals(format))
            {
                // Capitalize the first letter, everything else is lowercase.
                if (!string.IsNullOrEmpty(fieldValue))
                {
                    valuesToReturn[0] = fieldValue.Substring(0, 1).ToUpper(CultureInfo.CurrentCulture);
                    if (fieldValue.Length > 1)
                    {
                        valuesToReturn[0] = valuesToReturn[0] + fieldValue.Substring(1).ToLower(CultureInfo.CurrentCulture);
                    }
                }

                if (!string.IsNullOrEmpty(preText))
                {
                    valuesToReturn[1] = preText.Substring(0, 1).ToUpper(CultureInfo.CurrentCulture);
                    if (fieldValue.Length > 1)
                    {
                        valuesToReturn[1] = valuesToReturn[1] + preText.Substring(1).ToLower(CultureInfo.CurrentCulture);
                    }
                }

                if (!string.IsNullOrEmpty(postText))
                {
                    valuesToReturn[2] = postText.Substring(0, 1).ToUpper(CultureInfo.CurrentCulture);
                    if (fieldValue.Length > 1)
                    {
                        valuesToReturn[2] = valuesToReturn[2] + postText.Substring(1).ToLower(CultureInfo.CurrentCulture);
                    }
                }
            }
            else if ("Caps".Equals(format))
            {
                // Title casing: the first letter of every word should be capitalized.
                valuesToReturn[0] = ToTitleCase(fieldValue);
                valuesToReturn[1] = ToTitleCase(preText);
                valuesToReturn[2] = ToTitleCase(postText);
            }
            else
            {
                valuesToReturn[0] = fieldValue;
                valuesToReturn[1] = preText;
                valuesToReturn[2] = postText;
            }

            return valuesToReturn;
        }
        /// <summary>
        /// Title-cases a string, capitalizing the first letter of every word.
        /// </summary>
        /// <param name="toConvert">The string to convert.</param>
        /// <returns>The string after title-casing.</returns>
        internal static string ToTitleCase(string toConvert)
        {
            return ToTitleCaseHelper(toConvert, string.Empty);
        }
        /// <summary>
        /// Title-cases a string, capitalizing the first letter of every word.
        /// </summary>
        /// <param name="toConvert">The string to convert.</param>
        /// <param name="alreadyConverted">The part of the string already converted.  Seed with an empty string.</param>
        /// <returns>The string after title-casing.</returns>
        internal static string ToTitleCaseHelper(string toConvert, string alreadyConverted)
        {
            /*
             * Tail-recursive title-casing implementation.
             * Edge case: toConvert is empty, null, or just white space.  If so, return alreadyConverted.
             * Else: Capitalize the first letter of the first word in toConvert, append that to alreadyConverted and recur.
             */
            if (string.IsNullOrEmpty(toConvert))
            {
                return alreadyConverted;
            }
            else
            {
                int indexOfFirstSpace = toConvert.IndexOf(' ');
                string firstWord, restOfString;

                // Check to see if we're on the last word or if there are more.
                if (indexOfFirstSpace != -1)
                {
                    firstWord = toConvert.Substring(0, indexOfFirstSpace);
                    restOfString = toConvert.Substring(indexOfFirstSpace).Trim();
                }
                else
                {
                    firstWord = toConvert.Substring(0);
                    restOfString = string.Empty;
                }

                System.Text.StringBuilder sb = new StringBuilder();

                sb.Append(alreadyConverted);
                sb.Append(" ");
                sb.Append(firstWord.Substring(0, 1).ToUpper(CultureInfo.CurrentCulture));

                if (firstWord.Length > 1)
                {
                    sb.Append(firstWord.Substring(1).ToLower(CultureInfo.CurrentCulture));
                }

                return ToTitleCaseHelper(restOfString, sb.ToString());
            }
        }
        /// <summary>
        /// Executes the field switches on a given element.
        /// The possible switches are:
        /// <list>
        /// <li>dt : delete table</li>
        /// <li>dr : delete row</li>
        /// <li>dp : delete paragraph</li>
        /// </list>
        /// </summary>
        /// <param name="element">The element being operated on.</param>
        /// <param name="switches">The switched to be executed.</param>
        internal static void ExecuteSwitches(OpenXmlElement element, string[] switches)
        {
            if (switches == null || switches.Count() == 0)
            {
                return;
            }

            // check switches (switches are always lowercase)
            if (switches.Contains("dp"))
            {
                Paragraph p = GetFirstParent<Paragraph>(element);
                if (p != null)
                {
                    p.Remove();
                }
            }
            else if (switches.Contains("dr"))
            {
                DocumentFormat.OpenXml.Drawing.TableRow row = GetFirstParent<DocumentFormat.OpenXml.Drawing.TableRow>(element);
                if (row != null)
                {
                    row.Remove();
                }
            }
            else if (switches.Contains("dt"))
            {
                DocumentFormat.OpenXml.Drawing.Table table = GetFirstParent<DocumentFormat.OpenXml.Drawing.Table>(element);
                if (table != null)
                {
                    table.Remove();
                }
            }
        }
        /// <summary>
        /// Returns the first parent of a given <see cref="OpenXmlElement"/> that corresponds
        /// to the given type.
        /// This methods is different from the Ancestors-method on the OpenXmlElement in the sense that
        /// this method will return only the first-parent in direct line (closest to the given element).
        /// </summary>
        /// <typeparam name="T">The type of element being searched for.</typeparam>
        /// <param name="element">The element being examined.</param>
        /// <returns>The first parent of the element of the specified type.</returns>
        internal static T GetFirstParent<T>(OpenXmlElement element)
            where T : OpenXmlElement
        {
            if (element.Parent == null)
            {
                return null;
            }
            else if (element.Parent.GetType() == typeof(T))
            {
                return element.Parent as T;
            }
            else
            {
                return GetFirstParent<T>(element.Parent);
            }
        }
        /// <summary>
        /// Returns the fieldname and switches from the given mergefield-instruction
        /// Note: the switches are always returned lowercase !
        /// Note 2: options holds values for formatting and text to insert before and/or after the field value.
        ///         options[0] = Formatting (Upper, Lower, Caps a.k.a. title case, FirstCap)
        ///         options[1] = Text to insert before data
        ///         options[2] = Text to insert after data
        /// </summary>
        /// <param name="field">The field being examined.</param>
        /// <param name="switches">An array of switches to apply to the field.</param>
        /// <param name="options">Formatting options to apply.</param>
        /// <returns>The name of the field.</returns>
        internal static string GetFieldNameWithOptions(SimpleField field, out string[] switches, out string[] options)
        {
            var a = field.GetAttribute("instr", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
            switches = new string[0];
            options = new string[3];
            string fieldname = string.Empty;
            string instruction = a.Value;

            if (!string.IsNullOrEmpty(instruction))
            {
                Match m = instructionRegEx.Match(instruction);
                if (m.Success)
                {
                    fieldname = m.Groups["name"].ToString().Trim();
                    options[0] = m.Groups["Format"].Value.Trim();
                    options[1] = m.Groups["PreText"].Value.Trim();
                    options[2] = m.Groups["PostText"].Value.Trim();
                    int pos = fieldname.IndexOf('#');
                    if (pos > 0)
                    {
                        // Process the switches, correct the fieldname.
                        switches = fieldname.Substring(pos + 1).ToLower().Split(new char[] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                        fieldname = fieldname.Substring(0, pos);
                    }
                }
            }

            return fieldname;
        }
        public static void AddPageBreak(string filePath)
        {
            using (WordprocessingDocument myDoc = WordprocessingDocument.Open(filePath, true))
            {
                // Ajour page break à la fin
                MainDocumentPart mainPart = myDoc.MainDocumentPart;
                Paragraph para = new Paragraph(new Run((new Break() { Type = BreakValues.Page })));
                mainPart.Document.Body.InsertAfter(para, mainPart.Document.Body.LastChild);
                mainPart.Document.Save();
                myDoc.Close();
            }
        }

        public static void RemoveDataSource(string filePath)
        {
            using (WordprocessingDocument myDoc = WordprocessingDocument.Open(filePath, true))
            {
                // If the Document has settings remove them so the end user doesn't get prompted
                // to use the data source 
                DocumentSettingsPart settingsPart = myDoc.MainDocumentPart.GetPartsOfType<DocumentSettingsPart>().First();
                var oxeSettings = settingsPart.Settings.Where(a => a.LocalName == "mailMerge").FirstOrDefault();
                if (oxeSettings != null)
                {
                    settingsPart.Settings.RemoveChild(oxeSettings);
                    settingsPart.Settings.Save();
                }
            }
        }

        public static bool UnionDocumentsPowerBuilder(string destinationFile, params string[] fileToAddPaths)
        {
            try
            {
                List<Source> sources = new List<Source>();
                for (int idxPart = 0; idxPart < fileToAddPaths.Length; idxPart++)
                {
                    if (!string.IsNullOrEmpty(fileToAddPaths[idxPart]))
                    {
                        // remove dataSource popup
                        RemoveDataSource(fileToAddPaths[idxPart]);
                        // add page break
                        // ne pas faire de saut de page sur le dernier document
                        if (idxPart < fileToAddPaths.Length - 1)
                        {
                            AddPageBreak(fileToAddPaths[idxPart]);
                        }

                        // If you specify true for all documents in the list, then the section properties of 
                        // each document are copied.  If each document contains only one section, then the resulting document 
                        // the same number of sections as source documents.  The following code would result in a document 
                        // with two sections, each with their own headers (given that the source documents have only 
                        // one section each):
                        string partFileName = fileToAddPaths[idxPart];
                        sources.Add(new Source(partFileName));
                    }
                }
                DocumentBuilder.BuildDocument(sources, destinationFile);
                return true;
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                return false;
            }

        }
        public static bool UnionDocuments(string destinationFile, params string[] fileToAddPaths)
        {
            try
            {
                for (int i = 0; i < fileToAddPaths.Length; i++)
                {
                    if (!string.IsNullOrEmpty(fileToAddPaths[i]))
                    {
                        using (WordprocessingDocument myDoc = WordprocessingDocument.Open(destinationFile, true))
                        {
                            // Ajour page break à la fin
                            MainDocumentPart mainPart = myDoc.MainDocumentPart;
                            Paragraph para = new Paragraph(new Run((new Break() { Type = BreakValues.Page })));
                            mainPart.Document.Body.InsertAfter(para, mainPart.Document.Body.LastChild);
                            string altChunkId = "AltChunkId" + i;
                            AlternativeFormatImportPart chunk = mainPart.AddAlternativeFormatImportPart(AlternativeFormatImportPartType.WordprocessingML, altChunkId);
                            using (FileStream fileStream = File.Open(fileToAddPaths[i], FileMode.Open))
                            {
                                chunk.FeedData(fileStream);
                            }
                            AltChunk altChunk = new AltChunk();
                            altChunk.Id = altChunkId;
                            mainPart.Document.Body.InsertAfter(altChunk, mainPart.Document.Body.Elements<Paragraph>().Last());
                            mainPart.Document.Save();
                            myDoc.Close();
                        }
                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }

}

