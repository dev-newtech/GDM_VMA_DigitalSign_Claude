using Ngdm.App.Business.Base;
using Ngdm.App.Business.Services;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ngdm.App.ViewModels.Search;
using System.Web;
using System.IO;
using Ngdm.App.Business.TabRef;
using Ngdm.App.ViewModels.Fusion;
using Ngdm.App.Business.Talents;
using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.Contractants;
using Ngdm.App.Business.Plannings;
using Ngdm.App.Business.Compteurs;

namespace Ngdm.App.Business.Contrats
{
    public class ServiceFusion : ServiceContratBase
    {
        MappingContext<AutoMapperContratConfig> _mappingContext = null;

        public ServiceFusion(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperContratConfig>(SocieteCode);
        }


        public VMMandat RecupereDureeMandat(string metiCode, decimal idTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = "SELECT MAND_DURE_INIT, MAND_PREA_1, MAND_PREA_2, MAND_DURE_TACI";
                strSQL += " FROM Mandat ";
                strSQL += $" Where TALE_ID = {idTalent} AND METI_CODE='{metiCode}' and (TYMA_CODE='NOR' or TYMA_CODE='AAV')";

                VMMandat mandatVm = _context.Database.SqlQuery<VMMandat>(strSQL).FirstOrDefault();
                //if (mandatVm == null)
                //{
                //    mandatVm.MAND_DURE_INIT = "";
                //    mandatVm.MAND_PREA_1 = "";
                //    mandatVm.MAND_PREA_2 = "";
                //    mandatVm.MAND_DURE_TACI = "";
                //}
                return mandatVm;
            }

        }
        public SchemaFusion CreationChampsDeFusion_Mandat(VMSearchCritere critere, VMMandat tMandat = null)
        {
            decimal idMandat = critere.CritereItemCode.GetDecimalValue();
            if (tMandat == null)
            {
                ServiceMandat serviceMandat = new Mandats.ServiceMandat(CurrentUser);
                tMandat = serviceMandat.UnMandat(idMandat);
            }

            decimal? szIdTalent = critere.CritereItemId;
            string szIdSociete = critere.SocieteCode;
            // DateTime? DateDebutMandatOrigine = critere.CritereDateStart;
            string DateDebutMandatOrigine = critere.CritereType;

            ServiceTabRef serviceTabRef = new ServiceTabRef(CurrentUser);
            ServiceTalent _serviceTalent = new ServiceTalent(CurrentUser);
            ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);
            ServiceContrat _serviceContrat = new ServiceContrat(CurrentUser);

            string szCodeAgent = "";
            string szCodeAssistante = "";
            string szNomTalent = "";
            string szPrenomTalent = "";
            string szNomPatroSignataire = "";
            string szPrenomPatroSignataire = "";
            string szcodeCiv = "";
            //
            string compta = "";
            string presse = "";
            string DCD = "";
            string ResiFra = "";
            string Consignes = "";
            string MotCle = "";
            string RIB = "";
            string NomBanque = "";
            string Effectif = "";
            string AgentAutre1 = "";
            string AgentAutre2 = "";
            string PctAgentRef = "";
            string PctAgentAutre1 = "";
            string PctAgentAutre2 = "";
            string ModeReglement = "";
            string OeuvreRegr = "";
            string SupChap = "";
            string Iban = "";
            string Bic = "";

            string szSexe = "";
            string szLibCiv = "";


            _serviceTalent.TalentDescription(szIdTalent.GetStringValue(), ref szCodeAgent, ref szCodeAssistante, ref compta, ref presse, ref szNomTalent, ref DCD,
                                    ref szPrenomTalent, ref ResiFra, ref Consignes, ref MotCle, ref RIB, ref NomBanque, ref Effectif, ref szcodeCiv,
                                  ref AgentAutre1, ref AgentAutre2, ref PctAgentRef, ref PctAgentAutre1, ref PctAgentAutre2, ref szNomPatroSignataire, ref szPrenomPatroSignataire, ref ModeReglement, ref OeuvreRegr, ref SupChap, ref Iban, ref Bic);

            SchemaFusion schemaFusion = new SchemaFusion();

            //string strFicFusion = @"\\NEOSRV01\Shared\Ngdm\ContratsGDM\Modeles\fusion.txt";
            string strFicFusion = Path.Combine(GetPhysicalCheminAccesModeleContrat(), CST_Contrats.STI_CONTRAT_FIC_FUSION);
            if (!File.Exists(strFicFusion))
                return null;
            List<string> allRows = File.ReadLines(strFicFusion).ToList();
            string filedRow = allRows.FirstOrDefault();
            List<string> fielsLst = filedRow.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList();

            VMTalent talentBySoci = _serviceTalent.GetTalentByIdAndSoci(szIdTalent.GetDecimalValue(), szIdSociete);
            VMAdresse tAdresseFisc = serviceAdresse.GetAdresse<VMTalent>(CurrentUser.UserSocieteLoginCode, szIdTalent.GetDecimalValue(), CST_Common.STI_ADRESSE_FISCAL);
            VMAdresse tAdresseCorresp = serviceAdresse.GetAdresse<VMTalent>(CurrentUser.UserSocieteLoginCode, szIdTalent.GetDecimalValue(), CST_Common.STI_ADRESSE_CORRESP);

            Civilite civiliteVM;
            Assistante assistanteVM;
            Agent agentVM;
            Pays paysFiscVM;
            Pays paysCorresVM;
            Civilite civiliteSociReprVM;
            Civilite civiliteSociStatReprVM;

            using (EFDbContext _context = new EFDbContext())
            {
                civiliteVM = _context.Civilite.FirstOrDefault(p => p.CIVI_CODE == szcodeCiv);
                assistanteVM = _context.Assistante.FirstOrDefault(p => p.ASSI_CODE == szCodeAssistante);
                agentVM = _context.Agent.FirstOrDefault(p => p.AGEN_CODE == szCodeAgent);
                //recuperer le pay selon l'adresse fiscale
                paysFiscVM = _context.Pays.FirstOrDefault(p => p.PAYS_CODE == tAdresseFisc.PAYS_CODE);
                //recuperer le pay selon l'adresse Corres
                paysCorresVM = _context.Pays.FirstOrDefault(p => p.PAYS_CODE == tAdresseCorresp.PAYS_CODE);
                //recuperer la civilité selon la societe courrante
                civiliteSociReprVM = _context.Civilite.FirstOrDefault(p => p.CIVI_CODE == CurrentSociete.SOCI_REPR_CIVI_CODE);
                civiliteSociStatReprVM = _context.Civilite.FirstOrDefault(p => p.CIVI_CODE == CurrentSociete.SOCI_REPR_STAT_CIVI);
            }

            VMMandat DureesMandat = RecupereDureeMandat(tMandat.METI_CODE, tMandat.TALE_ID.GetDecimalValue());

            if (civiliteVM != null)
            {
                szSexe = civiliteVM.CIVI_SEXE;
                szLibCiv = civiliteVM.CIVI_LIBE;
            }

            foreach (string filedName in fielsLst)
            {
                VMChampFusion field = new VMChampFusion();
                field.FieldName = filedName;
                switch (filedName)
                {
                    case "ContractantNom": field.FieldValue = ""; break;
                    case "ContractantTypeSociete": field.FieldValue = ""; break;
                    case "ContractantCapital": field.FieldValue = ""; break;
                    case "ContractantLieuRCS": field.FieldValue = ""; break;
                    case "ContractantSIREN": field.FieldValue = ""; break;
                    case "ContractantRepresentant": field.FieldValue = ""; break;
                    case "ContractantQualite": field.FieldValue = ""; break;
                    //    ' -- infos adresses du contractant
                    case "ContractantAdrFiscLig1": field.FieldValue = ""; break;
                    case "ContractantAdrFiscLig2": field.FieldValue = ""; break;
                    case "ContractantAdrFiscLig3": field.FieldValue = ""; break;
                    case "ContractantAdrFiscCP": field.FieldValue = ""; break;
                    case "ContractantAdrFiscVille": field.FieldValue = ""; break;
                    case "ContractantAdrFiscPays": field.FieldValue = ""; break;
                    case "ContractantAdrFiscTel": field.FieldValue = ""; break;
                    case "ContractantAdrFiscFax": field.FieldValue = ""; break;
                    case "ContractantAdrCorrLig1": field.FieldValue = ""; break;
                    case "ContractantAdrCorrLig2": field.FieldValue = ""; break;
                    case "ContractantAdrCorrLig3": field.FieldValue = ""; break;
                    case "ContractantAdrCorrCP":
                        field.FieldValue = tAdresseCorresp.ADRE_CP.PruneField();
                        break;
                    case "ContractantAdrCorrVille": field.FieldValue = ""; break;
                    case "ContractantAdrCorrPays": field.FieldValue = ""; break;
                    case "ContractantAdrCorrTel": field.FieldValue = ""; break;
                    case "ContractantAdrCorrFax": field.FieldValue = ""; break;

                    //' -- infos talent
                    case "TalentNom":
                        field.FieldValue = $"{szLibCiv} {szPrenomTalent} {szNomTalent.ToUpper()}".PruneField();
                        break;

                    case "TalentSignature":
                        field.FieldValue = $"{szPrenomTalent} {szNomTalent.ToUpper()}";
                        break;
                    case "TalentSocieteSignataire":
                        field.FieldValue = (szSexe == "S") ? $"{szPrenomPatroSignataire} {szNomPatroSignataire.ToUpper()}" : "";
                        break;


                    case "AssistanteCode":
                        if (szCodeAssistante == "SAN" || szCodeAssistante == "SNS")
                            field.FieldValue = "";
                        else
                        {
                            if (tMandat.MAND_OPER_CODE == "FA")
                                field.FieldValue = tMandat.MAND_OPER_CODE;
                            else
                                field.FieldValue = szCodeAssistante;
                        }
                        break;
                    case "AssistanteNom":
                        if (szCodeAssistante == "SAN" || szCodeAssistante == "SNS")
                            field.FieldValue = "";
                        else
                        {
                            field.FieldValue = (assistanteVM != null) ? assistanteVM.ASSI_LIBE.PruneField() : "";
                        }
                        break;

                    case "AgentCode":
                        field.FieldValue = szCodeAgent;
                        break;

                    case "AgentNom":
                        field.FieldValue = (agentVM != null) ? $"{agentVM.CIVI_CODE.PruneField()} {agentVM.AGEN_PREN.PruneField()} {agentVM.AGEN_NOM.PruneField().ToUpper()}" : "";
                        break;

                    case "AgentSign":
                        field.FieldValue = (agentVM != null) ? $"{agentVM.AGEN_PREN.PruneField()} {agentVM.AGEN_NOM.PruneField().ToUpper()}" : "";
                        break;
                    //' -- infos adresses du talent
                    case "TalentAdrFiscLig1":
                        field.FieldValue = tAdresseFisc.ADRE_ADR1.PruneField();
                        break;
                    case "TalentAdrFiscLig2":
                        field.FieldValue = tAdresseFisc.ADRE_ADR2.PruneField();
                        break;
                    case "TalentAdrFiscLig3":
                        field.FieldValue = tAdresseFisc.ADRE_ADR3.PruneField();
                        break;
                    case "TalentAdrFiscCP":
                        field.FieldValue = tAdresseFisc.ADRE_CP.PruneField();
                        break;
                    case "TalentAdrFiscVille":
                        field.FieldValue = tAdresseFisc.ADRE_VILL.PruneField();
                        break;
                    case "TalentAdrFiscPays":
                        field.FieldValue = (paysFiscVM != null) ? paysFiscVM.PAYS_LIBE.PruneField() : "";
                        break;
                    case "TalentAdrFiscTel":
                        field.FieldValue = tAdresseFisc.ADRE_TEL.PruneField();
                        break;
                    case "TalentAdrFiscFax":
                        field.FieldValue = tAdresseFisc.ADRE_FAX.PruneField();
                        break;
                    case "TalentAdrCorrLig1":
                        field.FieldValue = tAdresseCorresp.ADRE_ADR1.PruneField();
                        break;
                    case "TalentAdrCorrLig2":
                        field.FieldValue = tAdresseCorresp.ADRE_ADR2.PruneField();
                        break;
                    case "TalentAdrCorrLig3":
                        field.FieldValue = tAdresseCorresp.ADRE_ADR3.PruneField();
                        break;
                    case "TalentAdrCorrCP":
                        field.FieldValue = tAdresseCorresp.ADRE_CP.PruneField();
                        break;
                    case "TalentAdrCorrVille":
                        field.FieldValue = tAdresseCorresp.ADRE_VILL.PruneField();
                        break;
                    case "TalentAdrCorrPays":
                        field.FieldValue = (paysCorresVM != null && paysCorresVM.PAYS_LIBE.ToUpper() != "FRANCE") ? paysCorresVM.PAYS_LIBE.PruneField() : "";
                        break;
                    case "TalentAdrCorrTel":
                        field.FieldValue = tAdresseCorresp.ADRE_TEL.PruneField();
                        break;
                    case "TalentAdrCorrFax":
                        field.FieldValue = tAdresseCorresp.ADRE_FAX.PruneField();
                        break;

                    // ' -- infos oeuvre
                    case "OeuvreCode": field.FieldValue = ""; break;
                    case "OeuvreTitre": field.FieldValue = ""; break;
                    case "OeuvreProducteurCode": field.FieldValue = ""; break;
                    case "OeuvreProducteurNom": field.FieldValue = ""; break;
                    case "OeuvreCategorieCode": field.FieldValue = ""; break;
                    case "OeuvreCategorieLibelle": field.FieldValue = ""; break;
                    case "OeuvreMetteurEnScene": field.FieldValue = ""; break;
                    case "OeuvreAuteur": field.FieldValue = ""; break;
                    case "OeuvreDialoguiste": field.FieldValue = ""; break;
                    case "OeuvreReference": field.FieldValue = ""; break;
                    case "OeuvreTVCode": field.FieldValue = ""; break;
                    case "OeuvreTVLibelle": field.FieldValue = ""; break;
                    case "OeuvreRegroupementCode": field.FieldValue = ""; break;
                    case "OeuvreRegroupementTitre": field.FieldValue = ""; break;
                    case "OeuvreAdaptateur": field.FieldValue = ""; break;
                    case "OeuvreEditeur": field.FieldValue = ""; break;
                    case "OeuvreScenariste": field.FieldValue = ""; break;
                    case "OeuvreLieu": field.FieldValue = ""; break;
                    case "OeuvreCoAuteur": field.FieldValue = ""; break;
                    case "OeuvreRealisateur": field.FieldValue = ""; break;

                    // ' -- infos affaire
                    case "AffaireCode": field.FieldValue = ""; break;
                    case "AffaireActiviteCode": field.FieldValue = ""; break;
                    case "AffaireActiviteLibelle": field.FieldValue = ""; break;
                    case "AffaireRole": field.FieldValue = ""; break;
                    case "AffaireMetierCode": field.FieldValue = ""; break;
                    case "AffaireMetierLibelle": field.FieldValue = ""; break;

                    //' infos société
                    case "SocieteCode":
                        field.FieldValue = CurrentSociete.SOCI_CODE.PruneField();
                        break;
                    case "SocieteNom":
                        field.FieldValue = CurrentSociete.SOCI_LIBE.PruneField();
                        break;
                    case "SocieteAdrLig1":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_LIG1.PruneField();
                        break;
                    case "SocieteAdrLig2":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_LIG2.PruneField();
                        break;
                    case "SocieteAdrLig3":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_LIG3.PruneField();
                        break;
                    case "SocieteAdrCP":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_CP.PruneField();
                        break;
                    case "SocieteAdrVille":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_VILL.PruneField();
                        break;
                    case "SocieteFax":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_FAX.PruneField();
                        break;
                    case "SocieteTel":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_TELE.PruneField();
                        break;
                    case "SocieteLicence":
                        field.FieldValue = CurrentSociete.SOCI_LICE.PruneField();
                        break;

                    //   'Info société Ajout VRD FC 441 13/12/2002

                    case "SocieteCapital":
                        field.FieldValue = CurrentSociete.SOCI_CAPI.PruneField();
                        break;
                    case "SocieteLieuRCS":
                        field.FieldValue = CurrentSociete.SOCI_LIEU_RCS.PruneField();
                        break;
                    case "SocieteSIREN":
                        field.FieldValue = CurrentSociete.SOCI_SIRE.PruneField();
                        break;
                    case "SocieteType":
                        field.FieldValue = CurrentSociete.SOCI_CIVI_CODE.PruneField();
                        break;
                    case "SocieteCiviliteRepr":
                        field.FieldValue = (civiliteSociReprVM != null) ? civiliteSociReprVM.CIVI_LIBE.PruneField() : "";
                        break;

                    case "SocieteRepr":
                        field.FieldValue = CurrentSociete.SOCI_REPR.PruneField();
                        break;

                    case "SocieteCiviStatRepr":
                        field.FieldValue = (civiliteSociStatReprVM != null) ? civiliteSociStatReprVM.CIVI_LIBE.PruneField() : "";
                        break;
                    case "SaOuSon":
                        field.FieldValue = (CurrentSociete.SOCI_REPR_STAT_CIVI == "M.") ? "son" : "sa";
                        break;

                    //   ' -- infos planning
                    case "PlanningLibelle1": field.FieldValue = ""; break;
                    case "PlanningLibelle10": field.FieldValue = ""; break;
                    case "PlanningLibelle11": field.FieldValue = ""; break;
                    case "PlanningLibelle12": field.FieldValue = ""; break;
                    case "PlanningLibelle2": field.FieldValue = ""; break;
                    case "PlanningLibelle3": field.FieldValue = ""; break;
                    case "PlanningLibelle4": field.FieldValue = ""; break;
                    case "PlanningLibelle5": field.FieldValue = ""; break;
                    case "PlanningLibelle6": field.FieldValue = ""; break;
                    case "PlanningLibelle7": field.FieldValue = ""; break;
                    case "PlanningLibelle8": field.FieldValue = ""; break;
                    case "PlanningLibelle9": field.FieldValue = ""; break;
                    case "PlanningLieu1": field.FieldValue = ""; break;
                    case "PlanningLieu10": field.FieldValue = ""; break;
                    case "PlanningLieu11": field.FieldValue = ""; break;
                    case "PlanningLieu12": field.FieldValue = ""; break;
                    case "PlanningLieu2": field.FieldValue = ""; break;
                    case "PlanningLieu3": field.FieldValue = ""; break;
                    case "PlanningLieu4": field.FieldValue = ""; break;
                    case "PlanningLieu5": field.FieldValue = ""; break;
                    case "PlanningLieu6": field.FieldValue = ""; break;
                    case "PlanningLieu7": field.FieldValue = ""; break;
                    case "PlanningLieu8": field.FieldValue = ""; break;
                    case "PlanningLieu9": field.FieldValue = ""; break;
                    case "PlanningNature1": field.FieldValue = ""; break;
                    case "PlanningNature10": field.FieldValue = ""; break;
                    case "PlanningNature11": field.FieldValue = ""; break;
                    case "PlanningNature12": field.FieldValue = ""; break;
                    case "PlanningNature2": field.FieldValue = ""; break;
                    case "PlanningNature3": field.FieldValue = ""; break;
                    case "PlanningNature4": field.FieldValue = ""; break;
                    case "PlanningNature5": field.FieldValue = ""; break;
                    case "PlanningNature6": field.FieldValue = ""; break;
                    case "PlanningNature7": field.FieldValue = ""; break;
                    case "PlanningNature8": field.FieldValue = ""; break;
                    case "PlanningNature9": field.FieldValue = ""; break;
                    case "PlanningPeriode1": field.FieldValue = ""; break;
                    case "PlanningPeriode10": field.FieldValue = ""; break;
                    case "PlanningPeriode11": field.FieldValue = ""; break;
                    case "PlanningPeriode12": field.FieldValue = ""; break;
                    case "PlanningPeriode2": field.FieldValue = ""; break;
                    case "PlanningPeriode3": field.FieldValue = ""; break;
                    case "PlanningPeriode4": field.FieldValue = ""; break;
                    case "PlanningPeriode5": field.FieldValue = ""; break;
                    case "PlanningPeriode6": field.FieldValue = ""; break;
                    case "PlanningPeriode7": field.FieldValue = ""; break;
                    case "PlanningPeriode8": field.FieldValue = ""; break;
                    case "PlanningPeriode9": field.FieldValue = ""; break;
                    case "PlanningPlage1": field.FieldValue = ""; break;
                    case "PlanningPlage10": field.FieldValue = ""; break;
                    case "PlanningPlage11": field.FieldValue = ""; break;
                    case "PlanningPlage12": field.FieldValue = ""; break;
                    case "PlanningPlage2": field.FieldValue = ""; break;
                    case "PlanningPlage3": field.FieldValue = ""; break;
                    case "PlanningPlage4": field.FieldValue = ""; break;
                    case "PlanningPlage5": field.FieldValue = ""; break;
                    case "PlanningPlage6": field.FieldValue = ""; break;
                    case "PlanningPlage7": field.FieldValue = ""; break;
                    case "PlanningPlage8": field.FieldValue = ""; break;
                    case "PlanningPlage9": field.FieldValue = ""; break;


                    //' zones calculées
                    case "ArticleMin":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "le" : "la";
                        break;
                    case "ArticleMaj":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "Le" : "La";
                        break;
                    case "ParticipePasse":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "" : "e";
                        break;
                    case "PronomSujetMin":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "il" : "elle";
                        break;
                    case "PronomSujetMaj":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "Il" : "Elle";
                        break;
                    case "PronomObjet":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "lui" : "elle";
                        break;
                    case "DemonstratifMin":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "celui ci" : "celle ci";
                        break;
                    case "DemonstratifMaj":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "Celui ci" : "Celle ci";
                        break;



                    //'infos à ajouter (GTD)
                    // 'fiche de cas 430
                    case "TalentCivilite":
                        field.FieldValue = szcodeCiv;
                        break;
                    case "TalentCiviliteLib":
                        field.FieldValue = szLibCiv;
                        break;
                    case "AffaireLangueRole": field.FieldValue = ""; break;

                    case "TalentAdrFiscQualite":
                        field.FieldValue = tAdresseFisc.ADRE_TITR.PruneField();
                        break;
                    case "TalentAdrFiscCorrespondant":
                        field.FieldValue = tAdresseFisc.ADRE_CORR.PruneField();
                        break;
                    case "TalentAdrCorrQualite":
                        field.FieldValue = tAdresseCorresp.ADRE_TITR.PruneField();
                        break;
                    case "TalentAdrCorrCorrespondant":
                        field.FieldValue = tAdresseCorresp.ADRE_CORR.PruneField();
                        break;

                    case "TalentRCS":
                        field.FieldValue = (talentBySoci != null) ? talentBySoci.TALE_NUM_SS.PruneField() : "";
                        break;
                    case "TalentCapital":
                        field.FieldValue = (talentBySoci != null) ? talentBySoci.TALE_ADRE_SS.PruneField() : "";
                        break;
                    case "TalentLieuRCS":
                        field.FieldValue = (talentBySoci != null) ? talentBySoci.TALE_NOM_MARI.PruneField() : "";
                        break;

                    // 'Mandat
                    //VOIR avec SST
                    case "MandatDureeInitiale":
                        if (tMandat.TYMA_CODE == CST_Mandats.STI_MANDAT_AVENANT_ATTENTE || tMandat.TYMA_CODE == CST_Mandats.STI_MANDAT_AVENANT_SIGNE)
                        {
                            field.FieldValue = DureesMandat.MAND_DURE_INIT.ToString().PruneField();
                        }
                        else
                            field.FieldValue = tMandat.MAND_DURE_INIT.ToString().PruneField();
                        break;
                    case "MandatDureeReconduction":
                        if (tMandat.TYMA_CODE == CST_Mandats.STI_MANDAT_AVENANT_ATTENTE || tMandat.TYMA_CODE == CST_Mandats.STI_MANDAT_AVENANT_SIGNE)
                        {
                            field.FieldValue = DureesMandat.MAND_DURE_TACI.ToString().PruneField();
                        }
                        else
                            field.FieldValue = tMandat.MAND_DURE_TACI.ToString().PruneField();
                        break;
                    case "MandatDureePreavis1":
                        if (tMandat.TYMA_CODE == CST_Mandats.STI_MANDAT_AVENANT_ATTENTE || tMandat.TYMA_CODE == CST_Mandats.STI_MANDAT_AVENANT_SIGNE)
                        {
                            field.FieldValue = DureesMandat.MAND_PREA_1.ToString().PruneField();
                        }
                        else
                            field.FieldValue = tMandat.MAND_PREA_1.ToString().PruneField();
                        break;
                    case "MandatDureePreavis2":
                        if (tMandat.TYMA_CODE == CST_Mandats.STI_MANDAT_AVENANT_ATTENTE || tMandat.TYMA_CODE == CST_Mandats.STI_MANDAT_AVENANT_SIGNE)
                        {
                            field.FieldValue = DureesMandat.MAND_PREA_2.ToString().PruneField();
                        }
                        else
                            field.FieldValue = tMandat.MAND_PREA_2.ToString().PruneField();
                        break;

                    case "MandatDateDebut":
                        field.FieldValue = (tMandat.MAND_DATE_DEBU?.ToString("d MMM yyyy")).PruneField();
                        break;

                    case "MandatOrigineDateDebut":
                        field.FieldValue = DateDebutMandatOrigine.ToString().PruneField();
                        break;
                    case "DateDuJour":
                        field.FieldValue = DateTime.Today.ToString("dd/MM/yyyy");
                        break;
                }
                schemaFusion.FieldList.Add(field);
            }
            return schemaFusion;
        }
        public SchemaFusion CreationChampsDeFusion_Contrat(VMSearchCritere critere, VMContrat tContrat = null)
        {
            #region declaration
            string szCodeAgent = "";
            string szCodeAssistante = "";
            string szNomTalent = "";
            string szPrenomTalent = "";
            string szNomPatroSignataire = "";
            string szPrenomPatroSignataire = "";
            string szcodeCiv = "";
            //
            string compta = "";
            string presse = "";
            string DCD = "";
            string ResiFra = "";
            string Consignes = "";
            string MotCle = "";
            string RIB = "";
            string NomBanque = "";
            string Effectif = "";
            string AgentAutre1 = "";
            string AgentAutre2 = "";
            string PctAgentRef = "";
            string PctAgentAutre1 = "";
            string PctAgentAutre2 = "";
            string ModeReglement = "";
            string OeuvreRegr = "";
            string SupChap = "";
            string Iban = "";
            string Bic = "";
            string szSexe = "";
            string szLibCiv = "";
            ServiceTabRef serviceTabRef = new ServiceTabRef(CurrentUser);
            ServiceTalent _serviceTalent = new ServiceTalent(CurrentUser);
            ServiceAdresse serviceAdresse = new ServiceAdresse(CurrentUser);
            ServiceContrat _serviceContrat = new ServiceContrat(CurrentUser);
            ServiceAffaire _serviceAffaire = new ServiceAffaire(CurrentUser);
            ServiceOeuvre _serviceOeuvre = new ServiceOeuvre(CurrentUser);
            ServiceContractant _serviceContractant = new ServiceContractant(CurrentUser);
            ServicePlanning _servicePlanning = new ServicePlanning(CurrentUser);
            ServiceComptages _serviceComptage = new ServiceComptages(CurrentUser);
            ServiceEngagement _serviceEngagement = new ServiceEngagement(CurrentUser);
            #endregion
            SchemaFusion schemaFusion = new SchemaFusion();
            decimal idAffaire = critere.CritereItemId.GetDecimalValue();
            if (idAffaire == 0)
            {
                ServiceContrat serviceMandat = new ServiceContrat(CurrentUser);

            }

            //récupération de l'ensemble des infos liées à une affaire
            VMAffaire tAffaire = _serviceAffaire.GetAffaire(idAffaire);

            if (tAffaire.OEUV_ID == null)
            {
                return new SchemaFusion();
            }
            _serviceTalent.TalentDescription(tAffaire.TALE_ID.GetStringValue(), ref szCodeAgent, ref szCodeAssistante, ref compta, ref presse, ref szNomTalent, ref DCD,
                        ref szPrenomTalent, ref ResiFra, ref Consignes, ref MotCle, ref RIB, ref NomBanque, ref Effectif, ref szcodeCiv,
                      ref AgentAutre1, ref AgentAutre2, ref PctAgentRef, ref PctAgentAutre1, ref PctAgentAutre2, ref szNomPatroSignataire, ref szPrenomPatroSignataire, ref ModeReglement, ref OeuvreRegr, ref SupChap, ref Iban, ref Bic);

            VMOeuvre tOeuvre = _serviceOeuvre.UneOeuvre(tAffaire.OEUV_ID);
            VMAdresse tAdresseFisc = serviceAdresse.GetAdresse<VMContractant>(CurrentUser.UserSocieteLoginCode, tAffaire.AFFA_CONT_COUR_ID.GetDecimalValue(), CST_Common.STI_ADRESSE_FISCAL);
            VMAdresse tAdresseCorresp = serviceAdresse.GetAdresse<VMContractant>(CurrentUser.UserSocieteLoginCode, tAffaire.AFFA_CONT_COUR_ID.GetDecimalValue(), CST_Common.STI_ADRESSE_CORRESP);
            VMAdresse tAdresseFiscTalent = serviceAdresse.GetAdresse<VMTalent>(CurrentUser.UserSocieteLoginCode, tAffaire.TALE_ID.GetDecimalValue(), CST_Common.STI_ADRESSE_FISCAL);
            VMAdresse tAdresseCorrespTalent = serviceAdresse.GetAdresse<VMTalent>(CurrentUser.UserSocieteLoginCode, tAffaire.TALE_ID.GetDecimalValue(), CST_Common.STI_ADRESSE_CORRESP);
            VMContractant tContractant = _serviceContractant.GetContractant(tAffaire.AFFA_CONT_COUR_ID.GetDecimalValue());
            VMPlanning tPlanningEnTete = _servicePlanning.GetPlanning(0, SocieteCode, tAffaire.AFFA_ID);
            List<VMDetail_Planning> tPlanning = _serviceEngagement.List(tPlanningEnTete.PLAN_ID);
            VMChaine chaineVM = _serviceComptage.GetChaine(tOeuvre.CHAI_CODE);
            VMTalent talentBySoci = _serviceTalent.GetTalentByIdAndSoci(tAffaire.TALE_ID.GetDecimalValue(), SocieteCode);

            Assistante assistanteVM;
            Agent agentVM;
            Civilite civiliteVM;
            Categorie_Oeuvre categorieOeuvreVM;
            Activite activiteVM;
            Metier metierVM;
            Pays paysFiscVM;
            Pays paysFiscTalentVM;
            Pays paysCorresVM;
            Pays paysCorresTalentVM;
            Langue langueVM;
            Civilite civiliteSociReprVM;
            Civilite civiliteSociStatReprVM;
            using (EFDbContext _context = new EFDbContext())
            {
                assistanteVM = _context.Assistante.FirstOrDefault(p => p.ASSI_CODE == tAffaire.ASSI_CODE);
                agentVM = _context.Agent.FirstOrDefault(p => p.AGEN_CODE == szCodeAgent);
                civiliteVM = _context.Civilite.FirstOrDefault(p => p.CIVI_CODE == szcodeCiv);
                categorieOeuvreVM = _context.Categorie_Oeuvre.FirstOrDefault(p => p.CATE_OEUV_CODE == tOeuvre.CATE_OEUV_CODE);
                activiteVM = _context.Activite.FirstOrDefault(p => p.ACTI_CODE == tAffaire.ACTI_CODE);
                metierVM = (activiteVM != null) ? _context.Metier.FirstOrDefault(p => p.METI_CODE == activiteVM.METI_CODE) : new Metier();
                //recuperer le pay selon l'adresse fiscale
                paysFiscVM = _context.Pays.FirstOrDefault(p => p.PAYS_CODE == tAdresseFisc.PAYS_CODE);
                paysFiscTalentVM = _context.Pays.FirstOrDefault(p => p.PAYS_CODE == tAdresseFiscTalent.PAYS_CODE);
                //recuperer le pay selon l'adresse Corres
                paysCorresVM = _context.Pays.FirstOrDefault(p => p.PAYS_CODE == tAdresseCorresp.PAYS_CODE);
                paysCorresTalentVM = _context.Pays.FirstOrDefault(p => p.PAYS_CODE == tAdresseCorrespTalent.PAYS_CODE);
                langueVM = _context.Langue.FirstOrDefault(p => p.LANG_CODE == tAffaire.LANG_CODE);
                //recuperer la civilité selon la societe courrante
                civiliteSociReprVM = _context.Civilite.FirstOrDefault(p => p.CIVI_CODE == CurrentSociete.SOCI_REPR_CIVI_CODE);
                civiliteSociStatReprVM = _context.Civilite.FirstOrDefault(p => p.CIVI_CODE == CurrentSociete.SOCI_REPR_STAT_CIVI);
            }
            string szTypeOeuvre = categorieOeuvreVM.CATE_OEUV_TYPE;
            string strFicFusion = Path.Combine(GetPhysicalCheminAccesModeleContrat(), CST_Contrats.STI_CONTRAT_FIC_FUSION);
            if (!File.Exists(strFicFusion))
                return null;
            List<string> allRows = File.ReadLines(strFicFusion).ToList();
            string filedRow = allRows.FirstOrDefault();
            List<string> fielsLst = filedRow.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            string szTemp = "";
            if (civiliteVM != null)
            {
                szSexe = civiliteVM.CIVI_SEXE.PruneField();
                szLibCiv = civiliteVM.CIVI_LIBE;
            }
            foreach (string filedName in fielsLst)
            {
                VMChampFusion field = new VMChampFusion();
                field.FieldName = filedName;
                switch (filedName)
                {
                    #region infos contractant
                    case "ContractantNom":
                        if (szSexe != CST_Common.STI_SOCIETE)
                        {
                            field.FieldValue = $"{tContractant.CIVI_CODE.PruneField()} {tContractant.CONT_NOM.PruneField()} {tContractant.CONT_PREN.PruneField()}";
                            szTemp = "";
                        }
                        else
                        {
                            field.FieldValue = $"{tContractant.CONT_NOM.PruneField()}";
                            szTemp = tContractant.CIVI_CODE;

                        }
                        break;
                    case "ContractantTypeSociete": field.FieldValue = szTemp; break;
                    case "ContractantCapital": field.FieldValue = tContractant.CONT_CAPI.PruneField(); break;
                    case "ContractantLieuRCS": field.FieldValue = tContractant.CONT_LIEU_RCS.PruneField(); break;
                    case "ContractantSIREN": field.FieldValue = tContractant.CONT_SIRE.PruneField().Substring(0, 8); break;
                    case "ContractantRepresentant": field.FieldValue = tContractant.CONT_REPR_LEGA.PruneField(); break;
                    case "ContractantQualite": field.FieldValue = tContractant.CONT_QUAL.PruneField(); break;
                    #endregion
                    #region infos adresses du contractant
                    //voir avec sst 
                    //Call cAnnuaire.RecupListeAnnuaire(, , , , , , CStr(szIdTalent))
                    // tAdresse = cAnnuaire.SePlacerDansRSAdresse(False, , STI_ADRESSE_FISCAL)
                    case "ContractantAdrFiscLig1": field.FieldValue = tAdresseFisc.ADRE_ADR1.PruneField(); break;
                    case "ContractantAdrFiscLig2": field.FieldValue = tAdresseFisc.ADRE_ADR2.PruneField(); break;
                    case "ContractantAdrFiscLig3": field.FieldValue = tAdresseFisc.ADRE_ADR3.PruneField(); break;
                    case "ContractantAdrFiscCP": field.FieldValue = tAdresseFisc.ADRE_CP.PruneField(); break;
                    case "ContractantAdrFiscVille": field.FieldValue = tAdresseFisc.ADRE_VILL.PruneField(); break;
                    case "ContractantAdrFiscPays": field.FieldValue = (paysFiscVM != null) ? paysFiscVM.PAYS_LIBE.PruneField() : ""; break;
                    case "ContractantAdrFiscTel": field.FieldValue = tAdresseFisc.ADRE_TEL.PruneField(); break;
                    case "ContractantAdrFiscFax": field.FieldValue = tAdresseFisc.ADRE_FAX.PruneField(); break;
                    case "ContractantAdrCorrLig1": field.FieldValue = tAdresseCorresp.ADRE_ADR1.PruneField(); break;
                    case "ContractantAdrCorrLig2": field.FieldValue = tAdresseCorresp.ADRE_ADR2.PruneField(); break;
                    case "ContractantAdrCorrLig3": field.FieldValue = tAdresseCorresp.ADRE_ADR3.PruneField(); break;
                    case "ContractantAdrCorrCP": field.FieldValue = tAdresseCorresp.ADRE_CP.PruneField(); break;
                    case "ContractantAdrCorrVille": field.FieldValue = tAdresseCorresp.ADRE_VILL.PruneField(); break;
                    case "ContractantAdrCorrPays": field.FieldValue = (paysCorresVM != null && paysCorresVM.PAYS_LIBE.ToUpper() != "FRANCE") ? paysCorresVM.PAYS_LIBE.PruneField() : ""; break;
                    case "ContractantAdrCorrTel": field.FieldValue = tAdresseCorresp.ADRE_TEL.PruneField(); break;
                    case "ContractantAdrCorrFax": field.FieldValue = tAdresseCorresp.ADRE_FAX.PruneField(); break;
                    #endregion
                    #region infos talent
                    //' -- infos talent
                    case "TalentNom":
                        field.FieldValue = $"{szLibCiv} {szPrenomTalent} {szNomTalent.ToUpper()}".PruneField();
                        break;

                    case "TalentSignature":
                        field.FieldValue = $"{szPrenomTalent} {szNomTalent.ToUpper()}";
                        break;
                    case "TalentSocieteSignataire":
                        field.FieldValue = (szSexe == "S") ? $"{szPrenomPatroSignataire} {szNomPatroSignataire.ToUpper()}" : "";
                        break;


                    case "AssistanteCode":
                        if (szCodeAssistante == "SAN" || szCodeAssistante == "SNS")
                            field.FieldValue = "";
                        else
                        {
                            field.FieldValue = tAffaire.ASSI_CODE;

                        }
                        break;
                    case "AssistanteNom":
                        if (szCodeAssistante == "SAN" || szCodeAssistante == "SNS")
                            field.FieldValue = "";
                        else
                        {
                            field.FieldValue = (assistanteVM != null) ? assistanteVM.ASSI_LIBE.PruneField() : "";
                        }
                        break;

                    case "AgentCode":
                        field.FieldValue = szCodeAgent;
                        break;

                    case "AgentNom":
                        field.FieldValue = (agentVM != null) ? $"{agentVM.CIVI_CODE.PruneField()} {agentVM.AGEN_PREN.PruneField()} {agentVM.AGEN_NOM.PruneField().ToUpper()}" : "";
                        break;

                    case "AgentSign":
                        field.FieldValue = (agentVM != null) ? $"{agentVM.AGEN_PREN.PruneField()} {agentVM.AGEN_NOM.PruneField().ToUpper()}" : "";
                        break;
                    #endregion
                    #region infos adresses du talent
                    //' -- infos adresses du talent
                    case "TalentAdrFiscLig1":
                        field.FieldValue = tAdresseFiscTalent.ADRE_ADR1.PruneField();
                        break;
                    case "TalentAdrFiscLig2":
                        field.FieldValue = tAdresseFiscTalent.ADRE_ADR2.PruneField();
                        break;
                    case "TalentAdrFiscLig3":
                        field.FieldValue = tAdresseFiscTalent.ADRE_ADR3.PruneField();
                        break;
                    case "TalentAdrFiscCP":
                        field.FieldValue = tAdresseFiscTalent.ADRE_CP.PruneField();
                        break;
                    case "TalentAdrFiscVille":
                        field.FieldValue = tAdresseFiscTalent.ADRE_VILL.PruneField();
                        break;
                    case "TalentAdrFiscPays":
                        field.FieldValue = (paysFiscTalentVM != null) ? paysFiscTalentVM.PAYS_LIBE.PruneField() : "";
                        break;
                    case "TalentAdrFiscTel":
                        field.FieldValue = tAdresseFiscTalent.ADRE_TEL.PruneField();
                        break;
                    case "TalentAdrFiscFax":
                        field.FieldValue = tAdresseFiscTalent.ADRE_FAX.PruneField();
                        break;
                    case "TalentAdrCorrLig1":
                        field.FieldValue = tAdresseCorrespTalent.ADRE_ADR1.PruneField();
                        break;
                    case "TalentAdrCorrLig2":
                        field.FieldValue = tAdresseCorrespTalent.ADRE_ADR2.PruneField();
                        break;
                    case "TalentAdrCorrLig3":
                        field.FieldValue = tAdresseCorrespTalent.ADRE_ADR3.PruneField();
                        break;
                    case "TalentAdrCorrCP":
                        field.FieldValue = tAdresseCorrespTalent.ADRE_CP.PruneField();
                        break;
                    case "TalentAdrCorrVille":
                        field.FieldValue = tAdresseCorrespTalent.ADRE_VILL.PruneField();
                        break;
                    case "TalentAdrCorrPays":
                        field.FieldValue = (paysCorresTalentVM != null) ? paysCorresTalentVM.PAYS_LIBE.PruneField() : "";
                        break;
                    case "TalentAdrCorrTel":
                        field.FieldValue = tAdresseCorrespTalent.ADRE_TEL.PruneField();
                        break;
                    case "TalentAdrCorrFax":
                        field.FieldValue = tAdresseCorrespTalent.ADRE_FAX.PruneField();
                        break;
                    #endregion
                    #region infos oeuvre
                    case "OeuvreCode": field.FieldValue = tOeuvre.OEUV_ID.ToString().PruneField(); break;
                    case "OeuvreTitre": field.FieldValue = tOeuvre.OEUV_TITR.PruneField(); break;
                    case "OeuvreProducteurCode": field.FieldValue = tOeuvre.OEUV_PROD_DROI?.ToString().PruneField(); break;
                    case "OeuvreProducteurNom":
                        VMContractant contractantDeOeuvre = _serviceContractant.GetContractant(tOeuvre.OEUV_PROD_DROI.GetDecimalValue());
                        VMCivilite civilitecontractantDeOeuvre = serviceTabRef.LoadTabRefFromDataStore<VMCivilite>(p => p.CIVI_CODE == contractantDeOeuvre.CIVI_CODE).FirstOrDefault();
                        field.FieldValue = (civilitecontractantDeOeuvre == null || civilitecontractantDeOeuvre.CIVI_SEXE == "S") ? contractantDeOeuvre.CONT_NOM.PruneField() : contractantDeOeuvre.CIVI_CODE.PruneField();
                        break;
                    case "OeuvreCategorieCode": field.FieldValue = tOeuvre.CATE_OEUV_CODE.PruneField(); break;
                    case "OeuvreCategorieLibelle":
                        field.FieldValue = categorieOeuvreVM?.CATE_OEUV_LIBE.PruneField();
                        break;
                    case "OeuvreRealisateur": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, true, false, true) == true) ? tOeuvre.OEUV_REAL.PruneField() : ""; break;
                    case "OeuvreMetteurEnScene": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, false, true) == true) ? tOeuvre.OEUV_REAL.PruneField() : ""; break;
                    case "OeuvreAuteur": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, false, true, false, true) == true) ? tOeuvre.OEUV_AUTE.PruneField() : ""; break;
                    case "OeuvreDialoguiste": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, true, false, true) == true) ? tOeuvre.OEUV_COAU.PruneField() : ""; break;
                    case "OeuvreReference": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, true, true, true) == true) ? tOeuvre.OEUV_REFE.PruneField() : ""; break;
                    case "OeuvreTVCode": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, false, false, true) == true) ? tOeuvre.CHAI_CODE.PruneField() : ""; break;
                    case "OeuvreTVLibelle": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, false, false, true) == true) ? chaineVM?.CHAI_LIBE.PruneField() : ""; break;
                    case "OeuvreRegroupementCode": field.FieldValue = tOeuvre.OEUV_REGR?.ToString().PruneField(); break;
                    case "OeuvreRegroupementTitre":
                        VMOeuvre oeuvreRegr = _serviceOeuvre.UneOeuvre(tOeuvre.OEUV_REGR);
                        field.FieldValue = (oeuvreRegr == null) ? "" : oeuvreRegr.OEUV_REGR_TITRE.PruneField(); break;
                    case "OeuvreAdaptateur": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, true, true, true) == true) ? tOeuvre.OEUV_ADAP.PruneField() : ""; break;
                    case "OeuvreEditeur": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, false, false, false, true) == true) ? tOeuvre.OEUV_EDIT.PruneField() : ""; break;
                    case "OeuvreScenariste": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, true, false, true) == true) ? tOeuvre.OEUV_AUTE.PruneField() : ""; break;
                    case "OeuvreLieu": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, false, true) == true) ? tOeuvre.OEUV_LIEU.PruneField() : ""; break;
                    case "OeuvreCoAuteur": field.FieldValue = (TypeOeuvreIN(szTypeOeuvre, false, true, false, true) == true) ? tOeuvre.OEUV_COAU.PruneField() : ""; break;

                    #endregion
                    #region infos affaire
                    case "AffaireCode": field.FieldValue = tAffaire.AFFA_ID.ToString().PruneField(); break;
                    case "AffaireActiviteCode": field.FieldValue = tAffaire.ACTI_CODE.PruneField(); break;
                    case "AffaireActiviteLibelle": field.FieldValue = activiteVM.ACTI_LIBE.PruneField(); break;
                    case "AffaireRole": field.FieldValue = tAffaire.AFFA_ROLE_TENU.PruneField(); break;
                    case "AffaireMetierCode": field.FieldValue = metierVM.METI_CODE.PruneField(); break;
                    case "AffaireMetierLibelle": field.FieldValue = metierVM.METI_LIBE.PruneField(); break;
                    #endregion
                    #region infos société
                    case "SocieteCode":
                        field.FieldValue = CurrentSociete.SOCI_CODE.PruneField();
                        break;
                    case "SocieteNom":
                        field.FieldValue = CurrentSociete.SOCI_LIBE.PruneField();
                        break;
                    case "SocieteAdrLig1":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_LIG1.PruneField();
                        break;
                    case "SocieteAdrLig2":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_LIG2.PruneField();
                        break;
                    case "SocieteAdrLig3":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_LIG3.PruneField();
                        break;
                    case "SocieteAdrCP":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_CP.PruneField();
                        break;
                    case "SocieteAdrVille":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_VILL.PruneField();
                        break;
                    case "SocieteFax":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_FAX.PruneField();
                        break;
                    case "SocieteTel":
                        field.FieldValue = CurrentSociete.SOCI_ADRE_TELE.PruneField();
                        break;
                    #endregion
                    #region  Info société Ajout VRD FC 441 13/12/2002

                    case "SocieteCapital":
                        field.FieldValue = CurrentSociete.SOCI_CAPI.PruneField();
                        break;
                    case "SocieteLieuRCS":
                        field.FieldValue = CurrentSociete.SOCI_LIEU_RCS.PruneField();
                        break;
                    case "SocieteSIREN":
                        field.FieldValue = CurrentSociete.SOCI_SIRE.PruneField();
                        break;
                    case "SocieteType":
                        field.FieldValue = CurrentSociete.SOCI_CIVI_CODE.PruneField();
                        break;
                    case "SocieteCiviliteRepr":
                        field.FieldValue = (civiliteSociReprVM != null) ? civiliteSociReprVM.CIVI_LIBE.PruneField() : "";
                        break;

                    case "SocieteRepr":
                        field.FieldValue = CurrentSociete.SOCI_REPR.PruneField();
                        break;

                    case "SocieteCiviStatRepr":
                        field.FieldValue = (civiliteSociStatReprVM != null) ? civiliteSociStatReprVM.CIVI_LIBE.PruneField() : "";
                        break;
                    case "SaOuSon":
                        field.FieldValue = (CurrentSociete.SOCI_REPR_STAT_CIVI == "M.") ? "son" : "sa";
                        break;
                    #endregion
                    #region-- infos planning ( version à améliorer)
                    case "PlanningLibelle1": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[1].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle10": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[10].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle11": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[11].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle12": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[12].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle2": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[2].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle3": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[3].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle4": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[4].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle5": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[5].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle6": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[6].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle7": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[7].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle8": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[8].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLibelle9": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[9].ENGA_LIBE.PruneField() : ""; break;
                    case "PlanningLieu1": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[1].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu10": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[10].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu11": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[11].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu12": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[12].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu2": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[2].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu3": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[3].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu4": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[4].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu5": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[5].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu6": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[6].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu7": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[7].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu8": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[8].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningLieu9": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[9].ENGA_LIEU.PruneField() : ""; break;
                    case "PlanningNature1": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[1].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature10": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[10].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature11": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[11].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature12": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[12].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature2": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[2].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature3": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[3].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature4": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[4].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature5": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[5].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature6": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[6].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature7": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[7].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature8": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[8].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningNature9": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[9].NAPL_CODE.PruneField() : ""; break;
                    case "PlanningPeriode1": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[1].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode10": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[10].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode11": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[11].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode12": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[12].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode2": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[2].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode3": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[3].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode4": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[4].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode5": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[5].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode6": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[6].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode7": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[7].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode8": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[8].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPeriode9": field.FieldValue = (tPlanning.Count() != 0) ? tPlanning[9].ENGA_DATE?.ToString("mmmm yyyyy").PruneField() : ""; break;
                    case "PlanningPlage1": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[1].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage10": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[10].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage11": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[11].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage12": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[12].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage2": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[2].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage3": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[3].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage4": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[4].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage5": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[5].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage6": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[6].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage7": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[7].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage8": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[8].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;
                    case "PlanningPlage9": field.FieldValue = (tPlanning.Count() != 0) ? (tPlanning[9].ENGA_PLAG.Replace(";", ",")).Replace("-", " à ").PruneField() : ""; break;

                    #endregion
                    #region--  zones calculées
                    case "ArticleMin":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "le" : "la";
                        break;
                    case "ArticleMaj":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "Le" : "La";
                        break;
                    case "ParticipePasse":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "" : "e";
                        break;
                    case "PronomSujetMin":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "il" : "elle";
                        break;
                    case "PronomSujetMaj":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "Il" : "Elle";
                        break;
                    case "PronomObjet":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "lui" : "elle";
                        break;
                    case "DemonstratifMin":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "celui ci" : "celle ci";
                        break;
                    case "DemonstratifMaj":
                        field.FieldValue = (szSexe == CST_Common.STI_HOMME) ? "Celui ci" : "Celle ci";
                        break;
                    #endregion
                    #region-- 'infos à ajouter (GTD)
                    // 'fiche de cas 430
                    case "TalentCivilite":
                        field.FieldValue = szcodeCiv;
                        break;
                    case "TalentCiviliteLib":
                        field.FieldValue = szLibCiv;
                        break;
                    case "AffaireLangueRole": field.FieldValue = langueVM?.LANG_LIBE.PruneField(); break;

                    case "TalentAdrFiscQualite":
                        field.FieldValue = tAdresseFiscTalent.ADRE_TITR.PruneField();
                        break;
                    case "TalentAdrFiscCorrespondant":
                        field.FieldValue = tAdresseFiscTalent.ADRE_CORR.PruneField();
                        break;
                    case "TalentAdrCorrQualite":
                        field.FieldValue = tAdresseCorrespTalent.ADRE_TITR.PruneField();
                        break;
                    case "TalentAdrCorrCorrespondant":
                        field.FieldValue = tAdresseCorrespTalent.ADRE_CORR.PruneField();
                        break;

                    case "TalentRCS":
                        field.FieldValue = (talentBySoci != null) ? talentBySoci.TALE_NUM_SS.PruneField() : "";
                        break;
                    case "TalentCapital":
                        field.FieldValue = (talentBySoci != null) ? talentBySoci.TALE_NOM_MARI.PruneField() : "";
                        break;
                    case "TalentLieuRCS":
                        field.FieldValue = (talentBySoci != null) ? talentBySoci.TALE_ADRE_SS.PruneField() : "";
                        break;
                        #endregion
                }
                schemaFusion.FieldList.Add(field);

            }
            return schemaFusion;
        }

        private bool TypeOeuvreIN(string szTypeOeuvre, bool blCinema, bool blTheatre = false,
                                  bool blTV = false, bool blLivre = false, bool blDivers = false)
        {
            /*
             Private Function TypeOeuvreIN(ByVal varTypeOeuvre As Variant, Optional ByVal blCinema As Boolean = False, _
                              Optional ByVal blTheatre As Boolean = False, Optional ByVal blTV As Boolean = False, _
                              Optional ByVal blLivre As Boolean = False, Optional ByVal blDivers As Boolean = False) As Boolean

      TypeOeuvreIN = False
      If varTypeOeuvre = STI_CODE_FICIN And blCinema Then TypeOeuvreIN = True
      If varTypeOeuvre = STI_CODE_THEA And blTheatre Then TypeOeuvreIN = True
      If varTypeOeuvre = STI_CODE_FITV And blTV Then TypeOeuvreIN = True
      If varTypeOeuvre = STI_CODE_LIVRE And blLivre Then TypeOeuvreIN = True
      If varTypeOeuvre = STI_CODE_DIV And blDivers Then TypeOeuvreIN = True
    End Function
               */
            return ((szTypeOeuvre == CST_Oeuvres.STI_CODE_FICIN && blCinema)
                    || (szTypeOeuvre == CST_Oeuvres.STI_CODE_THEA && blTheatre)
                    || (szTypeOeuvre == CST_Oeuvres.STI_CODE_FITV && blTV)
                    || (szTypeOeuvre == CST_Oeuvres.STI_CODE_LIVRE && blLivre)
                    || (szTypeOeuvre == CST_Oeuvres.STI_CODE_DIV && blDivers));
        }
    }
}