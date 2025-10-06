using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using System.Runtime.InteropServices;
using EFI.COM.OAGIS.V4;

namespace corr.integration.msglistener.listener;

public class StringWriterUtf8 : System.IO.StringWriter
{
    public override Encoding Encoding
    {
        get
        {
            return Encoding.UTF8;
        }
    }
}

public static class BODExtension
{
    public static string Serialize(object o)
    {
        Type ty = o.GetType();
        System.Xml.Serialization.XmlSerializer x = new System.Xml.Serialization.XmlSerializer(ty);
        StringWriterUtf8 sw = new StringWriterUtf8();
        x.Serialize(sw, o);
        return sw.ToString();           
    }

    public static object Deserialize(string pPayload)
    {
        object o = null;
        XmlDocument xml = new XmlDocument();
        xml.LoadXml(pPayload);
        Type ty = Type.GetType("EFI.BOD." + xml.DocumentElement.Name + "TypeEFI", false, true);
        if (ty != null)
        {
            using (XmlReader reader = XmlReader.Create(new StringReader(pPayload)))
            {
                reader.MoveToContent();
                o = new XmlSerializer(ty).Deserialize(reader);
            }
        }
        return o;
    }

    public static T Deserialize<T>(string pPayload)
    {
        object o = null;
        using (XmlReader reader = XmlReader.Create(new StringReader(pPayload)))
        {
            reader.MoveToContent();
            o = new XmlSerializer(typeof(T)).Deserialize(reader);
        }
        return (T)o;
    }

    /// <summary>
    /// Use this function to get the IDs as it will give options for pulling different types of IDs
    /// </summary>
    /// <param name="pIdSet">The array of IDs</param>
    /// <param name="pType">The type of ID you wants to Pull</param>
    /// <returns>ID for the Type requested</returns>
    public static string GetID(IDSetTypeEFI[] pIdSet, string pAgencyID, IDSetEnumerationTypeEFI pType = IDSetEnumerationTypeEFI.PrimaryID)
    {
        if (IsAssigned(pIdSet))
            foreach (IDSetTypeEFI idset in pIdSet)
                if (IsAssigned(idset))
                    if (idset.idSetType == pType)
                        foreach (IDTypeEFI id in idset.ID)
                            if (id.schemeAgencyID == AgencyIDToBODAgencyID(pAgencyID))
                                return id.Value;

        return "";
    }

    /// <summary>
    /// Checks if a passed in Type is Assigned or not
    /// </summary>
    /// <param name="obj">The Object the needs to be Checked</param>
    /// <returns>True if the object is Assigned</returns>
    public static Boolean IsAssigned(Object obj)
    {
        return (obj != null);
    }

    public static SchemeAgencyEnumerationTypeEFI AgencyIDToBODAgencyID(string pAgencyId)
    {
        switch (pAgencyId)
        {
            case string _ID when _ID.Equals("PFL"): return SchemeAgencyEnumerationTypeEFI.PFL;
        }
        return SchemeAgencyEnumerationTypeEFI.CUSTOMER;
    }

    public static string GetSenderID(BusinessObjectDocumentTypeEFI pBaseBODObj)
    {
        return pBaseBODObj.ApplicationArea.Sender.ID?[0].schemeAgencyID ?? "";
    }
}
