using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Web;
using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;
using Microsoft.EntityFrameworkCore;
using corr.integration.domain;
using CTI.RollStockManagementService.Utilities;
using corr.integration.common;
using corr.integration.common.model;


namespace corr.integration.infrastructure.ctidbrepo
{
    internal static class CBSAPIStringConstants
    {
        public const string Accepted = "ACCEPTED";
        public const string Rejected = "REJECTED";
    }



    public class ImportBaseRepo
    {

        private ResponsePayload _responsePayload;
        public ResponsePayload responsePayload
        {
            get
            {
                if (_responsePayload == null)
                    _responsePayload = new ResponsePayload();
                return _responsePayload;
            }
        }

        private readonly CorrDataDbContext _context;
        public ImportBaseRepo(CorrDataDbContext context)
        {
            _context = context;
        }

        public void ReportError(string field, string errorMessage, string path)
        {

            responsePayload.Status = CBSAPIStringConstants.Rejected;

            if (responsePayload.error == null)
                responsePayload.error = new List<ErrorModal>();

            responsePayload.error.Add(new ErrorModal
            {
                field = field,
                errormessage = errorMessage,
                path = path
            });
        }

        protected ExternalIDDto GetTexternalId<T>(T entity, string party) where T : SyncEntityDto
        {
            var extEntity = entity.ExternalID.FirstOrDefault();   //check party when more clarity is available
            if (extEntity != null)
            {
                extEntity.SystemValue = IntegrationHelper.GetPartySystemID(extEntity.Party);

            }
            return extEntity;
        }


        public string GetSettingSystemWide(string key)
        {
            string rvalue = string.Empty;
            var configSettings = _context.ConfigSettings.FirstOrDefault(i => i.Item == key);
            if (configSettings == null)
            {
                var configSettingsRecDicts = _context.ConfigSettingsRecDicts.FirstOrDefault(i => i.Item == key);
                if (configSettingsRecDicts == null)
                {
                    Debug.WriteLine(string.Format("Error in RollStockConfiguration can't find key {0}", key));
                }
                else
                {
                    rvalue = configSettingsRecDicts.Defaultvalue;
                }
            }
            else
            {
                rvalue = configSettings.Setting;
            }

            rvalue = !string.IsNullOrEmpty(rvalue) && (rvalue == "1" || rvalue.ToLower() == "true") ? "true" : "false";
            return rvalue;
        }
        public string GetSetting(string key)
        {
            string rvalue = string.Empty;
            var configSettings = _context.ConfigSettings.FirstOrDefault(i => i.Item == key && i.ApplicationID == 4);
            if (configSettings == null)
            {
                var configSettingsRecDicts = _context.ConfigSettingsRecDicts.FirstOrDefault(i => i.Item == key && i.ApplicationId == 4);
                if (configSettingsRecDicts == null)
                {
                    Debug.WriteLine(string.Format("Error in RollStockConfiguration can't find key {0}", key));
                }
                else
                {
                    rvalue = configSettingsRecDicts.Defaultvalue;
                }
            }
            else
            {
                rvalue = configSettings.Setting;
            }

            return rvalue;
        }

        public string GetGeneralSetting(string key)
        {
            string rvalue = string.Empty;
            var configSettings = _context.ConfigSettings.FirstOrDefault(i => i.Item == key);
            if (configSettings == null)
            {
                var configSettingsRecDicts = _context.ConfigSettingsRecDicts.FirstOrDefault(i => i.Item == key);
                if (configSettingsRecDicts == null)
                {
                    Debug.WriteLine(string.Format("Error in RollStockConfiguration can't find key {0}", key));
                }
                else
                {
                    rvalue = configSettingsRecDicts.Defaultvalue;
                }
            }
            else
            {
                rvalue = configSettings.Setting;
            }
            return rvalue;
        }
    }
}