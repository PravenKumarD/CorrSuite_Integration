using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CTI.RollStockManagementService.Utilities
{
    

    public class IntegrationHelper
    {
        public enum IntegrationType
        {
            Unknown = -1,
            Autocount = 0,
            DigitalStoreFront = 1,
            ECRM = 3,
            EFlow = 4,
            IQuote = 5,
            Lector = 6,
            Monarch = 7,
            Radius = 8,
            Technique = 9,
            PBS = 10,
            ThirdParty = 11,
            SAGE = 12,
            BCD = 14
        }

        public static int GetPartySystemID(string system)
        {
            int retVal;

            switch (system)
            {
                case "ACT":
                    retVal = (int)IntegrationType.Autocount;
                    break;
                case "DSF":
                    retVal = (int)IntegrationType.DigitalStoreFront;
                    break;
                case "CRM":
                    retVal = (int)IntegrationType.ECRM;
                    break;
                case "EFL":
                    retVal = (int)IntegrationType.EFlow;
                    break;
                case "IQT":
                    retVal = (int)IntegrationType.IQuote;
                    break;
                case "LEC":
                    retVal = (int)IntegrationType.Lector;
                    break;
                case "MON":
                    retVal = (int)IntegrationType.Monarch;
                    break;
                case "RAD":
                    retVal = (int)IntegrationType.Radius;
                    break;
                case "TEC":
                    retVal = (int)IntegrationType.Technique;
                    break;
                case "PBS":
                    retVal = (int)IntegrationType.PBS;
                    break;
                case "3RD":
                    retVal = (int)IntegrationType.ThirdParty;
                    break;
                case "BCD":
                    retVal = (int)IntegrationType.ThirdParty;
                    break;
                default:
                    retVal = (int)IntegrationType.ThirdParty;
                    break;
            }

            return retVal; 
        }

        public static string GetPartyId(IntegrationType system)
        {
            string retVal = "";

            switch (system)
            {
                case IntegrationType.Autocount:
                    retVal = "ACT";
                    break;
                case IntegrationType.DigitalStoreFront:
                    retVal = "DSF";
                    break;
                case IntegrationType.ECRM:
                    retVal = "CRM";
                    break;
                case IntegrationType.EFlow:
                    retVal = "EFL";
                    break;
                case IntegrationType.IQuote:
                    retVal = "IQT";
                    break;
                case IntegrationType.Lector:
                    retVal = "LEC";
                    break;
                case IntegrationType.Monarch:
                    retVal = "MON";
                    break;
                case IntegrationType.Radius:
                    retVal = "RAD";
                    break;
                case IntegrationType.Technique:
                    retVal = "TEC";
                    break;
                case IntegrationType.PBS:
                    retVal = "PBS";
                    break;
                case IntegrationType.SAGE:
                    retVal = "SAGE";
                    break;
                case IntegrationType.ThirdParty:
                    retVal = "3RD";
                    break;
                case IntegrationType.BCD:
                    retVal = "BCD";
                    break;
                default:
                    retVal = "unknown";
                    break;
            }
            return retVal;
        }
    }
}