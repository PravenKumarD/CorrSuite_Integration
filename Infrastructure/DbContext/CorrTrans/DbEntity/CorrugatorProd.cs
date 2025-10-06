using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;

[Table("CORRUGATORPROD")]
public partial class CorrugatorProd
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32? TRANSACTIONINDEX { get; set; }

	//SETUPID - varchar - MaxLength 20
	[Column("SETUPID")]
	[MaxLength(20)]
	public string? SETUPID { get; set; }

	//SETUPPRODSEGMENTNO - int - MaxLength 0
	[Column("SETUPPRODSEGMENTNO")]
	public Int32? SETUPPRODSEGMENTNO { get; set; }

	//SEGMENTREASON - varchar - MaxLength 2
	[Column("SEGMENTREASON")]
	[MaxLength(2)]
	public string? SEGMENTREASON { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//CORRCODE - varchar - MaxLength 6
	[Column("CORRCODE")]
	[MaxLength(6)]
	public string? CORRCODE { get; set; }

	//SHIFTID - varchar - MaxLength 3
	[Column("SHIFTID")]
	[MaxLength(3)]
	public string? SHIFTID { get; set; }

	//TEAMID - varchar - MaxLength 3
	[Column("TEAMID")]
	[MaxLength(3)]
	public string? TEAMID { get; set; }

	//TEAMSIZE - smallint - MaxLength 0
	[Column("TEAMSIZE")]
	public Int16? TEAMSIZE { get; set; }

	//BOARDWIDTH - float - MaxLength 0
	[Column("BOARDWIDTH")]
	public double? BOARDWIDTH { get; set; }

	//GRADEID - varchar - MaxLength 30
	[Column("GRADEID")]
	[MaxLength(30)]
	public string? GRADEID { get; set; }

	//UKORDERID - varchar - MaxLength 15
	[Column("UKORDERID")]
	[MaxLength(15)]
	public string? UKORDERID { get; set; }

	//UKPARTID - varchar - MaxLength 3
	[Column("UKPARTID")]
	[MaxLength(3)]
	public string? UKPARTID { get; set; }

	//UKOPERATIONNO - smallint - MaxLength 0
	[Column("UKOPERATIONNO")]
	public Int16? UKOPERATIONNO { get; set; }

	//UKBLANKWIDTH - float - MaxLength 0
	[Column("UKBLANKWIDTH")]
	public double? UKBLANKWIDTH { get; set; }

	//UKBLANKLENGTH - float - MaxLength 0
	[Column("UKBLANKLENGTH")]
	public double? UKBLANKLENGTH { get; set; }

	//UKTOTALQTY - int - MaxLength 0
	[Column("UKTOTALQTY")]
	public Int32? UKTOTALQTY { get; set; }

	//UKGOODQTY - int - MaxLength 0
	[Column("UKGOODQTY")]
	public Int32? UKGOODQTY { get; set; }

	//UKGOODQTYAUX - int - MaxLength 0
	[Column("UKGOODQTYAUX")]
	public Int32? UKGOODQTYAUX { get; set; }

	//UKWASTEQTYAUX - int - MaxLength 0
	[Column("UKWASTEQTYAUX")]
	public Int32? UKWASTEQTYAUX { get; set; }

	//UKPLANNEDQTY - int - MaxLength 0
	[Column("UKPLANNEDQTY")]
	public Int32? UKPLANNEDQTY { get; set; }

	//UKPLANNEDTOTAL - int - MaxLength 0
	[Column("UKPLANNEDTOTAL")]
	public Int32? UKPLANNEDTOTAL { get; set; }

	//UKNUMBERACROSS - int - MaxLength 0
	[Column("UKNUMBERACROSS")]
	public Int32? UKNUMBERACROSS { get; set; }

	//UKCOMPLETEFLAG - varchar - MaxLength 1
	[Column("UKCOMPLETEFLAG")]
	[MaxLength(1)]
	public string? UKCOMPLETEFLAG { get; set; }

	//MKORDERID - varchar - MaxLength 15
	[Column("MKORDERID")]
	[MaxLength(15)]
	public string? MKORDERID { get; set; }

	//MKPARTID - varchar - MaxLength 3
	[Column("MKPARTID")]
	[MaxLength(3)]
	public string? MKPARTID { get; set; }

	//MKOPERATIONNO - smallint - MaxLength 0
	[Column("MKOPERATIONNO")]
	public Int16? MKOPERATIONNO { get; set; }

	//MKBLANKWIDTH - float - MaxLength 0
	[Column("MKBLANKWIDTH")]
	public double? MKBLANKWIDTH { get; set; }

	//MKBLANKLENGTH - float - MaxLength 0
	[Column("MKBLANKLENGTH")]
	public double? MKBLANKLENGTH { get; set; }

	//MKTOTALQTY - int - MaxLength 0
	[Column("MKTOTALQTY")]
	public Int32? MKTOTALQTY { get; set; }

	//MKGOODQTY - int - MaxLength 0
	[Column("MKGOODQTY")]
	public Int32? MKGOODQTY { get; set; }

	//MKGOODQTYAUX - int - MaxLength 0
	[Column("MKGOODQTYAUX")]
	public Int32? MKGOODQTYAUX { get; set; }

	//MKWASTEQTYAUX - int - MaxLength 0
	[Column("MKWASTEQTYAUX")]
	public Int32? MKWASTEQTYAUX { get; set; }

	//MKPLANNEDQTY - int - MaxLength 0
	[Column("MKPLANNEDQTY")]
	public Int32? MKPLANNEDQTY { get; set; }

	//MKPLANNEDTOTAL - int - MaxLength 0
	[Column("MKPLANNEDTOTAL")]
	public Int32? MKPLANNEDTOTAL { get; set; }

	//MKNUMBERACROSS - int - MaxLength 0
	[Column("MKNUMBERACROSS")]
	public Int32? MKNUMBERACROSS { get; set; }

	//MKCOMPLETEFLAG - varchar - MaxLength 1
	[Column("MKCOMPLETEFLAG")]
	[MaxLength(1)]
	public string? MKCOMPLETEFLAG { get; set; }

	//LKORDERID - varchar - MaxLength 15
	[Column("LKORDERID")]
	[MaxLength(15)]
	public string? LKORDERID { get; set; }

	//LKPARTID - varchar - MaxLength 3
	[Column("LKPARTID")]
	[MaxLength(3)]
	public string? LKPARTID { get; set; }

	//LKOPERATIONNO - smallint - MaxLength 0
	[Column("LKOPERATIONNO")]
	public Int16? LKOPERATIONNO { get; set; }

	//LKBLANKWIDTH - float - MaxLength 0
	[Column("LKBLANKWIDTH")]
	public double? LKBLANKWIDTH { get; set; }

	//LKBLANKLENGTH - float - MaxLength 0
	[Column("LKBLANKLENGTH")]
	public double? LKBLANKLENGTH { get; set; }

	//LKTOTALQTY - int - MaxLength 0
	[Column("LKTOTALQTY")]
	public Int32? LKTOTALQTY { get; set; }

	//LKGOODQTY - int - MaxLength 0
	[Column("LKGOODQTY")]
	public Int32? LKGOODQTY { get; set; }

	//LKGOODQTYAUX - int - MaxLength 0
	[Column("LKGOODQTYAUX")]
	public Int32? LKGOODQTYAUX { get; set; }

	//LKWASTEQTYAUX - int - MaxLength 0
	[Column("LKWASTEQTYAUX")]
	public Int32? LKWASTEQTYAUX { get; set; }

	//LKPLANNEDQTY - int - MaxLength 0
	[Column("LKPLANNEDQTY")]
	public Int32? LKPLANNEDQTY { get; set; }

	//LKPLANNEDTOTAL - int - MaxLength 0
	[Column("LKPLANNEDTOTAL")]
	public Int32? LKPLANNEDTOTAL { get; set; }

	//LKNUMBERACROSS - int - MaxLength 0
	[Column("LKNUMBERACROSS")]
	public Int32? LKNUMBERACROSS { get; set; }

	//LKCOMPLETEFLAG - varchar - MaxLength 1
	[Column("LKCOMPLETEFLAG")]
	[MaxLength(1)]
	public string? LKCOMPLETEFLAG { get; set; }

	//ACTUALSTARTDATE - datetime - MaxLength 0
	[Column("ACTUALSTARTDATE")]
	public DateTime? ACTUALSTARTDATE { get; set; }

	//ACTUALSTARTTIME - varchar - MaxLength 6
	[Column("ACTUALSTARTTIME")]
	[MaxLength(6)]
	public string? ACTUALSTARTTIME { get; set; }

	//ACTUALENDDATE - datetime - MaxLength 0
	[Column("ACTUALENDDATE")]
	public DateTime? ACTUALENDDATE { get; set; }

	//ACTUALENDTIME - varchar - MaxLength 6
	[Column("ACTUALENDTIME")]
	[MaxLength(6)]
	public string? ACTUALENDTIME { get; set; }

	//LINER1 - varchar - MaxLength 8
	[Column("LINER1")]
	[MaxLength(8)]
	public string? LINER1 { get; set; }

	//MEDIUM1 - varchar - MaxLength 8
	[Column("MEDIUM1")]
	[MaxLength(8)]
	public string? MEDIUM1 { get; set; }

	//LINER2 - varchar - MaxLength 8
	[Column("LINER2")]
	[MaxLength(8)]
	public string? LINER2 { get; set; }

	//MEDIUM2 - varchar - MaxLength 8
	[Column("MEDIUM2")]
	[MaxLength(8)]
	public string? MEDIUM2 { get; set; }

	//LINER3 - varchar - MaxLength 8
	[Column("LINER3")]
	[MaxLength(8)]
	public string? LINER3 { get; set; }

	//MEDIUM3 - varchar - MaxLength 8
	[Column("MEDIUM3")]
	[MaxLength(8)]
	public string? MEDIUM3 { get; set; }

	//LINER4 - varchar - MaxLength 8
	[Column("LINER4")]
	[MaxLength(8)]
	public string? LINER4 { get; set; }

	//LINER1WIDTH - float - MaxLength 0
	[Column("LINER1WIDTH")]
	public double? LINER1WIDTH { get; set; }

	//MEDIUM1WIDTH - float - MaxLength 0
	[Column("MEDIUM1WIDTH")]
	public double? MEDIUM1WIDTH { get; set; }

	//LINER2WIDTH - float - MaxLength 0
	[Column("LINER2WIDTH")]
	public double? LINER2WIDTH { get; set; }

	//MEDIUM2WIDTH - float - MaxLength 0
	[Column("MEDIUM2WIDTH")]
	public double? MEDIUM2WIDTH { get; set; }

	//LINER3WIDTH - float - MaxLength 0
	[Column("LINER3WIDTH")]
	public double? LINER3WIDTH { get; set; }

	//MEDIUM3WIDTH - float - MaxLength 0
	[Column("MEDIUM3WIDTH")]
	public double? MEDIUM3WIDTH { get; set; }

	//LINER4WIDTH - float - MaxLength 0
	[Column("LINER4WIDTH")]
	public double? LINER4WIDTH { get; set; }

	//LASTEDITDATE - datetime - MaxLength 0
	[Column("LASTEDITDATE")]
	public DateTime? LASTEDITDATE { get; set; }

	//LASTEDITTIME - varchar - MaxLength 6
	[Column("LASTEDITTIME")]
	[MaxLength(6)]
	public string? LASTEDITTIME { get; set; }
	
	[Column("TOTALDURATION")]
public double? TOTALDURATION { get; set; }

//RELATIVERATE - float - MaxLength 0
[Column("RELATIVERATE")]
public double? RELATIVERATE { get; set; }

//SETUPLINK - int - MaxLength 0
[Column("SETUPLINK")]
public int? SETUPLINK { get; set; }

//GRADEBASISWEIGHT - int - MaxLength 0
[Column("GRADEBASISWEIGHT")]
public int? GRADEBASISWEIGHT { get; set; }

//PRODUCTIONDATE - datetime - MaxLength 0
[Column("PRODUCTIONDATE")]
public DateTime? PRODUCTIONDATE { get; set; }

//UKMACHINETIME - int - MaxLength 0
[Column("UKMACHINETIME")]
public int? UKMACHINETIME { get; set; }

//MKMACHINETIME - int - MaxLength 0
[Column("MKMACHINETIME")]
public int? MKMACHINETIME { get; set; }

//LKMACHINETIME - int - MaxLength 0
[Column("LKMACHINETIME")]
public int? LKMACHINETIME { get; set; }

//UKOPSTEPNO - float - MaxLength 0
[Column("UKOPSTEPNO")]
public double? UKOPSTEPNO { get; set; }

//MKOPSTEPNO - float - MaxLength 0
[Column("MKOPSTEPNO")]
public double? MKOPSTEPNO { get; set; }

//LKOPSTEPNO - float - MaxLength 0
[Column("LKOPSTEPNO")]
public double? LKOPSTEPNO { get; set; }

//SHIFTSTARTDATETIME - datetime - MaxLength 0
[Column("SHIFTSTARTDATETIME")]
public DateTime? SHIFTSTARTDATETIME { get; set; }

//SHIFTENDDATETIME - datetime - MaxLength 0
[Column("SHIFTENDDATETIME")]
public DateTime? SHIFTENDDATETIME { get; set; }

//ACTIVESHIFT - int - MaxLength 0
[Column("ACTIVESHIFT")]
public int? ACTIVESHIFT { get; set; }

//SETUPENDDATETIME - datetime - MaxLength 0
[Column("SETUPENDDATETIME")]
public DateTime? SETUPENDDATETIME { get; set; }

//SETUPENDTIME - varchar - MaxLength 6
[Column("SETUPENDTIME")]
[MaxLength(6)]
public string? SETUPENDTIME { get; set; }

//NOTIFICATIONCODE - varchar - MaxLength 10
[Column("NOTIFICATIONCODE")]
[MaxLength(10)]
public string? NOTIFICATIONCODE { get; set; }

//TARGETRUNSPEED - int - MaxLength 0
[Column("TARGETRUNSPEED")]
public int? TARGETRUNSPEED { get; set; }

//RATEDRUNSPEED - int - MaxLength 0
[Column("RATEDRUNSPEED")]
public int? RATEDRUNSPEED { get; set; }

//PCORDERID - varchar - MaxLength 15
[Column("PCORDERID")]
[MaxLength(15)]
public string? PCORDERID { get; set; }

//UKPORDERID - varchar - MaxLength 15
[Column("UKPORDERID")]
[MaxLength(15)]
public string? UKPORDERID { get; set; }

//UKPOPARTID - varchar - MaxLength 15
[Column("UKPOPARTID")]
[MaxLength(15)]
public string? UKPOPARTID { get; set; }

//UKLOTID - varchar - MaxLength 10
[Column("UKLOTID")]
[MaxLength(10)]
public string? UKLOTID { get; set; }

//MKPORDERID - varchar - MaxLength 15
[Column("MKPORDERID")]
[MaxLength(15)]
public string? MKPORDERID { get; set; }

//MKPOPARTID - varchar - MaxLength 15
[Column("MKPOPARTID")]
[MaxLength(15)]
public string? MKPOPARTID { get; set; }

//MKLOTID - varchar - MaxLength 10
[Column("MKLOTID")]
[MaxLength(10)]
public string? MKLOTID { get; set; }

//LKPORDERID - varchar - MaxLength 15
[Column("LKPORDERID")]
[MaxLength(15)]
public string? LKPORDERID { get; set; }

//LKPOPARTID - varchar - MaxLength 15
[Column("LKPOPARTID")]
[MaxLength(15)]
public string? LKPOPARTID { get; set; }

//LKLOTID - varchar - MaxLength 10
[Column("LKLOTID")]
[MaxLength(10)]
public string? LKLOTID { get; set; }

//SETUPINSTRUCTIONS - varchar - MaxLength 254
[Column("SETUPINSTRUCTIONS")]
[MaxLength(254)]
public string? SETUPINSTRUCTIONS { get; set; }

//REVIEWEDFLAG - int - MaxLength 0
[Column("REVIEWEDFLAG")]
public int? REVIEWEDFLAG { get; set; }

//UKNOTIFICATIONCODE - varchar - MaxLength 10
[Column("UKNOTIFICATIONCODE")]
[MaxLength(10)]
public string? UKNOTIFICATIONCODE { get; set; }

//MKNOTIFICATIONCODE - varchar - MaxLength 10
[Column("MKNOTIFICATIONCODE")]
[MaxLength(10)]
public string? MKNOTIFICATIONCODE { get; set; }

//LKNOTIFICATIONCODE - varchar - MaxLength 10
[Column("LKNOTIFICATIONCODE")]
[MaxLength(10)]
public string? LKNOTIFICATIONCODE { get; set; }

//UKTOTALUNITQTY - int - MaxLength 0
[Column("UKTOTALUNITQTY")]
public int? UKTOTALUNITQTY { get; set; }

//UKGOODUNITQTY - int - MaxLength 0
[Column("UKGOODUNITQTY")]
public int? UKGOODUNITQTY { get; set; }

//UKGOODUNITQTYAUX - int - MaxLength 0
[Column("UKGOODUNITQTYAUX")]
public int? UKGOODUNITQTYAUX { get; set; }

//UKWASTEUNITQTYAUX - int - MaxLength 0
[Column("UKWASTEUNITQTYAUX")]
public int? UKWASTEUNITQTYAUX { get; set; }

//UKPLANNEDUNITQTY - int - MaxLength 0
[Column("UKPLANNEDUNITQTY")]
public int? UKPLANNEDUNITQTY { get; set; }

//UKPLANNEDUNITTOTAL - int - MaxLength 0
[Column("UKPLANNEDUNITTOTAL")]
public int? UKPLANNEDUNITTOTAL { get; set; }

//MKTOTALUNITQTY - int - MaxLength 0
[Column("MKTOTALUNITQTY")]
public int? MKTOTALUNITQTY { get; set; }

//MKGOODUNITQTY - int - MaxLength 0
[Column("MKGOODUNITQTY")]
public int? MKGOODUNITQTY { get; set; }

//MKGOODUNITQTYAUX - int - MaxLength 0
[Column("MKGOODUNITQTYAUX")]
public int? MKGOODUNITQTYAUX { get; set; }

//MKWASTEUNITQTYAUX - int - MaxLength 0
[Column("MKWASTEUNITQTYAUX")]
public int? MKWASTEUNITQTYAUX { get; set; }

//MKPLANNEDUNITQTY - int - MaxLength 0
[Column("MKPLANNEDUNITQTY")]
public int? MKPLANNEDUNITQTY { get; set; }

//MKPLANNEDUNITTOTAL - int - MaxLength 0
[Column("MKPLANNEDUNITTOTAL")]
public int? MKPLANNEDUNITTOTAL { get; set; }

//LKTOTALUNITQTY - int - MaxLength 0
[Column("LKTOTALUNITQTY")]
public int? LKTOTALUNITQTY { get; set; }

//LKGOODUNITQTY - int - MaxLength 0
[Column("LKGOODUNITQTY")]
public int? LKGOODUNITQTY { get; set; }

//LKGOODUNITQTYAUX - int - MaxLength 0
[Column("LKGOODUNITQTYAUX")]
public int? LKGOODUNITQTYAUX { get; set; }

//LKWASTEUNITQTYAUX - int - MaxLength 0
[Column("LKWASTEUNITQTYAUX")]
public int? LKWASTEUNITQTYAUX { get; set; }

//LKPLANNEDUNITQTY - int - MaxLength 0
[Column("LKPLANNEDUNITQTY")]
public int? LKPLANNEDUNITQTY { get; set; }

//LKPLANNEDUNITTOTAL - int - MaxLength 0
[Column("LKPLANNEDUNITTOTAL")]
public int? LKPLANNEDUNITTOTAL { get; set; }

//UKLINER1WEIGHT - float - MaxLength 0
[Column("UKLINER1WEIGHT")]
public double? UKLINER1WEIGHT { get; set; }

//UKMEDIUM1WEIGHT - float - MaxLength 0
[Column("UKMEDIUM1WEIGHT")]
public double? UKMEDIUM1WEIGHT { get; set; }

//UKLINER2WEIGHT - float - MaxLength 0
[Column("UKLINER2WEIGHT")]
public double? UKLINER2WEIGHT { get; set; }

//UKMEDIUM2WEIGHT - float - MaxLength 0
[Column("UKMEDIUM2WEIGHT")]
public double? UKMEDIUM2WEIGHT { get; set; }

//UKLINER3WEIGHT - float - MaxLength 0
[Column("UKLINER3WEIGHT")]
public double? UKLINER3WEIGHT { get; set; }

//UKMEDIUM3WEIGHT - float - MaxLength 0
[Column("UKMEDIUM3WEIGHT")]
public double? UKMEDIUM3WEIGHT { get; set; }

//UKLINER4WEIGHT - float - MaxLength 0
[Column("UKLINER4WEIGHT")]
public double? UKLINER4WEIGHT { get; set; }

//MKLINER1WEIGHT - float - MaxLength 0
[Column("MKLINER1WEIGHT")]
public double? MKLINER1WEIGHT { get; set; }

//MKMEDIUM1WEIGHT - float - MaxLength 0
[Column("MKMEDIUM1WEIGHT")]
public double? MKMEDIUM1WEIGHT { get; set; }

//MKLINER2WEIGHT - float - MaxLength 0
[Column("MKLINER2WEIGHT")]
public double? MKLINER2WEIGHT { get; set; }

//MKMEDIUM2WEIGHT - float - MaxLength 0
[Column("MKMEDIUM2WEIGHT")]
public double? MKMEDIUM2WEIGHT { get; set; }

//MKLINER3WEIGHT - float - MaxLength 0
[Column("MKLINER3WEIGHT")]
public double? MKLINER3WEIGHT { get; set; }

//MKMEDIUM3WEIGHT - float - MaxLength 0
[Column("MKMEDIUM3WEIGHT")]
public double? MKMEDIUM3WEIGHT { get; set; }

//MKLINER4WEIGHT - float - MaxLength 0
[Column("MKLINER4WEIGHT")]
public double? MKLINER4WEIGHT { get; set; }

//LKLINER1WEIGHT - float - MaxLength 0
[Column("LKLINER1WEIGHT")]
public double? LKLINER1WEIGHT { get; set; }

//LKMEDIUM1WEIGHT - float - MaxLength 0
[Column("LKMEDIUM1WEIGHT")]
public double? LKMEDIUM1WEIGHT { get; set; }

//LKLINER2WEIGHT - float - MaxLength 0
[Column("LKLINER2WEIGHT")]
public double? LKLINER2WEIGHT { get; set; }

//LKMEDIUM2WEIGHT - float - MaxLength 0
[Column("LKMEDIUM2WEIGHT")]
public double? LKMEDIUM2WEIGHT { get; set; }

//LKLINER3WEIGHT - float - MaxLength 0
[Column("LKLINER3WEIGHT")]
public double? LKLINER3WEIGHT { get; set; }

//LKMEDIUM3WEIGHT - float - MaxLength 0
[Column("LKMEDIUM3WEIGHT")]
public double? LKMEDIUM3WEIGHT { get; set; }

//LKLINER4WEIGHT - float - MaxLength 0
[Column("LKLINER4WEIGHT")]
public double? LKLINER4WEIGHT { get; set; }

//UKORDERROTATEFLAG - int - MaxLength 0
[Column("UKORDERROTATEFLAG")]
public int? UKORDERROTATEFLAG { get; set; }

//MKORDERROTATEFLAG - int - MaxLength 0
[Column("MKORDERROTATEFLAG")]
public int? MKORDERROTATEFLAG { get; set; }

//LKORDERROTATEFLAG - int - MaxLength 0
[Column("LKORDERROTATEFLAG")]
public int? LKORDERROTATEFLAG { get; set; }

//CTISETUPID - varchar - MaxLength 10
[Column("CTISETUPID")]
[MaxLength(10)]
public string? CTISETUPID { get; set; }

}
