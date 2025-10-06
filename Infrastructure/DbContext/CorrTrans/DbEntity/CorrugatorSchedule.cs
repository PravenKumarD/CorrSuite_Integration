using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;

[Table("CORRUGATORSCHEDULE")]
public partial class CorrugatorSchedule
{
	//TRANSACTIONINDEX - int - MaxLength 0
	[Column("TRANSACTIONINDEX")]
	public Int32? TRANSACTIONINDEX { get; set; }

	//SETUPID - varchar - MaxLength 20
	[Column("SETUPID")]
	[MaxLength(20)]
	public string? SETUPID { get; set; }

	//BOARDWIDTH - float - MaxLength 0
	[Column("BOARDWIDTH")]
	public double? BOARDWIDTH { get; set; }

	//PLANTID - varchar - MaxLength 10
	[Column("PLANTID")]
	[MaxLength(10)]
	public string? PLANTID { get; set; }

	//CORRCODE - varchar - MaxLength 6
	[Column("CORRCODE")]
	[MaxLength(6)]
	public string? CORRCODE { get; set; }

	//GRADEID - varchar - MaxLength 30
	[Column("GRADEID")]
	[MaxLength(30)]
	public string? GRADEID { get; set; }

	//PLANNEDSTARTDATE - datetime - MaxLength 0
	[Column("PLANNEDSTARTDATE")]
	public DateTime? PLANNEDSTARTDATE { get; set; }

	//PLANNEDSTARTTIME - varchar - MaxLength 6
	[Column("PLANNEDSTARTTIME")]
	[MaxLength(6)]
	public string? PLANNEDSTARTTIME { get; set; }

	//PLANNEDENDDATE - datetime - MaxLength 0
	[Column("PLANNEDENDDATE")]
	public DateTime? PLANNEDENDDATE { get; set; }

	//PLANNEDENDTIME - varchar - MaxLength 6
	[Column("PLANNEDENDTIME")]
	[MaxLength(6)]
	public string? PLANNEDENDTIME { get; set; }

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
	
	// SETUPLINK - int
    [Column("SETUPLINK")]
    public int? SETUPLINK { get; set; }

    // TEST - int
    [Column("TEST")]
    public int? TEST { get; set; }

    // UKOPSTEPNO - int
    [Column("UKOPSTEPNO")]
    public int? UKOPSTEPNO { get; set; }

    // MKOPSTEPNO - int
    [Column("MKOPSTEPNO")]
    public int? MKOPSTEPNO { get; set; }

    // LKOPSTEPNNO - int
    [Column("LKOPSTEPNNO")]
    public int? LKOPSTEPNNO { get; set; }

    // UKNEXTWORKCENTERID - varchar (assumed MaxLength 20)
    [Column("UKNEXTWORKCENTERID")]
    [MaxLength(20)]
    public string? UKNEXTWORKCENTERID { get; set; }

    // UKNEXTWORKCENTERDESC - varchar (assumed MaxLength 100)
    [Column("UKNEXTWORKCENTERDESC")]
    [MaxLength(100)]
    public string? UKNEXTWORKCENTERDESC { get; set; }

    // MKNEXTWORKCENTERID - varchar (assumed MaxLength 20)
    [Column("MKNEXTWORKCENTERID")]
    [MaxLength(20)]
    public string? MKNEXTWORKCENTERID { get; set; }

    // MKNEXTWORKCENTERDESC - varchar (assumed MaxLength 100)
    [Column("MKNEXTWORKCENTERDESC")]
    [MaxLength(100)]
    public string? MKNEXTWORKCENTERDESC { get; set; }

    // LKNEXTWORKCENTERID - varchar (assumed MaxLength 20)
    [Column("LKNEXTWORKCENTERID")]
    [MaxLength(20)]
    public string? LKNEXTWORKCENTERID { get; set; }

    // LKNEXTWORKCENTERDESC - varchar (assumed MaxLength 100)
    [Column("LKNEXTWORKCENTERDESC")]
    [MaxLength(100)]
    public string? LKNEXTWORKCENTERDESC { get; set; }

    // UKPLANNEDUNITQTY - int
    [Column("UKPLANNEDUNITQTY")]
    public int? UKPLANNEDUNITQTY { get; set; }

    // UKPLANNEDUNITTOTAL - int
    [Column("UKPLANNEDUNITTOTAL")]
    public int? UKPLANNEDUNITTOTAL { get; set; }

    // MKPLANNEDUNITQTY - int
    [Column("MKPLANNEDUNITQTY")]
    public int? MKPLANNEDUNITQTY { get; set; }

    // MKPLANNEDUNITTOTAL - int
    [Column("MKPLANNEDUNITTOTAL")]
    public int? MKPLANNEDUNITTOTAL { get; set; }

    // LKPLANNEDUNITQTY - int
    [Column("LKPLANNEDUNITQTY")]
    public int? LKPLANNEDUNITQTY { get; set; }

    // LKPLANNEDUNITTOTAL - int
    [Column("LKPLANNEDUNITTOTAL")]
    public int? LKPLANNEDUNITTOTAL { get; set; }

    // CTISETUPID - varchar (assumed MaxLength 20)
    [Column("CTISETUPID")]
    [MaxLength(20)]
    public string? CTISETUPID { get; set; }

    // SETUPINSTRUCTIONS - varchar (assumed MaxLength 255)
    [Column("SETUPINSTRUCTIONS")]
    [MaxLength(255)]
    public string? SETUPINSTRUCTIONS { get; set; }

    // UKORDERINSTR - varchar (assumed MaxLength 255)
    [Column("UKORDERINSTR")]
    [MaxLength(255)]
    public string? UKORDERINSTR { get; set; }

    // MKORDERINSTR - varchar (assumed MaxLength 255)
    [Column("MKORDERINSTR")]
    [MaxLength(255)]
    public string? MKORDERINSTR { get; set; }

    // LKORDERINSTR - varchar (assumed MaxLength 255)
    [Column("LKORDERINSTR")]
    [MaxLength(255)]
    public string? LKORDERINSTR { get; set; }

}
