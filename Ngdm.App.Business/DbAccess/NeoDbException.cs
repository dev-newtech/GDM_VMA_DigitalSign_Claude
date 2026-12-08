using Ngdm.App.Business.Messages;
using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.DbAccess
{
    public static class NeoDbException
    {

        public static string GetDbExceptionMesage(this System.Exception exception)
        {
            DbUpdateConcurrencyException concurrencyEx = exception as DbUpdateConcurrencyException;
            if (concurrencyEx != null)
            {
                // A custom exception of yours for concurrency issues
                return new NeoDbAccessException(concurrencyEx).GetMessages();
            }
            NeoDbAccessException exDbGen = null;
            DbUpdateException dbUpdateEx = exception as DbUpdateException;
            if (dbUpdateEx != null)
            {
                if (dbUpdateEx.InnerException != null
                        && dbUpdateEx.InnerException.InnerException != null)
                {
                    SqlException sqlException = dbUpdateEx.InnerException.InnerException as SqlException;
                    if (sqlException != null)
                    {
                        switch (sqlException.Number)
                        {
                            case 2627:  // Unique constraint error
                            case 547:   // Constraint check violation
                            case 2601:  // Duplicated key row error
                                        // Constraint violation exception
                                NeoDbConstraintException exDb = new NeoDbConstraintException(sqlException);
                                return exDb.Message;   // A custom exception of yours for concurrency issues

                            default:
                                // A custom exception of yours for other DB issues
                                exDbGen = new NeoDbAccessException(dbUpdateEx.InnerException);
                                return exDbGen.Message;
                        }
                    }
                    exDbGen = new NeoDbAccessException(dbUpdateEx.InnerException);
                    return exDbGen.Message;
                }
            }
            else
            {
                SqlException dbSqlEx = exception as SqlException;
                if (dbSqlEx != null)
                {
                    switch (dbSqlEx.Number)
                    {
                        case 2627:  // Unique constraint error
                        case 547:   // Constraint check violation
                        case 2601:  // Duplicated key row error
                                    // Constraint violation exception
                            NeoDbConstraintException exDb = new NeoDbConstraintException(dbSqlEx);
                            return exDb.Message;   // A custom exception of yours for concurrency issues

                        default:
                            // A custom exception of yours for other DB issues
                            exDbGen = new NeoDbAccessException(dbSqlEx.InnerException);
                            return exDbGen.Message;
                    }
                }
            }
            return exception.GetMessages();
        }

    }

    public class NeoDbConstraintException : System.Exception
    {
        private readonly string userFreindlyMessage = "";
        private readonly string systemMessage = "";
        public NeoDbConstraintException(SqlException sqlException) : base()
        {
            systemMessage = sqlException.GetMessages();
            switch (sqlException.Number)
            {
                case 2627:  // Unique constraint error, Violation of primary key. Handle Exception
                    userFreindlyMessage = NeoMessages.GetString("General_App_ErrorPrimaryKeyViolation");
                    break;

                case 547:   // Constraint check violation
                    userFreindlyMessage = NeoMessages.GetString("General_App_ErrorCheckConstraint");
                    break;

                case 2601:  // Duplicated key row error, Record is in System
                    userFreindlyMessage = NeoMessages.GetString("General_App_ErrorDuplicateKey");
                    break;

                default:
                    // General write DataBase Error
                    userFreindlyMessage = NeoMessages.GetString("General_App_ErrorDbWriteException");
                    break;
            }
        }
        public override string Message
        {
            get
            {
                string message = userFreindlyMessage;
#if DEBUG
                message += "\n" + systemMessage;
#endif
                return message;

            }
        }

    }
    public class NeoDbAccessException : System.Exception
    {
        private readonly string userFreindlyMessage = "";
        private readonly string systemMessage = "";
        public NeoDbAccessException(System.Exception generalException) : base()
        {
            systemMessage = generalException.GetMessages();
            // General write DataBase Error
            userFreindlyMessage = NeoMessages.GetString("General_App_ErrorDbWriteException");
        }
        public override string Message
        {
            get
            {
                string message = userFreindlyMessage;
#if DEBUG
                message += Environment.NewLine + systemMessage;
#endif
                return message;

            }
        }

    }
}
