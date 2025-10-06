using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models
{
	[Table("BOARDGRADE")]
	public partial class BoardGrade
	{
		//TRANSACTIONINDEX - int - MaxLength 0
		[Column("TRANSACTIONINDEX")]
		public Int32? TRANSACTIONINDEX { get; set; }

		//PLANTID - varchar - MaxLength 10
		[Column("PLANTID")]
		[MaxLength(10, ErrorMessage = "PLANTID cannot exceed 10 characters.")]
		public string? PLANTID { get; set; }

		//GRADEID - varchar - MaxLength 30
		[Column("GRADEID")]
		[MaxLength(50, ErrorMessage = "GRADEID cannot exceed 50 characters.")]
		public string? GRADEID { get; set; }

		//WEIGHT - float - MaxLength 0
		[Column("WEIGHT")]
		public double? WEIGHT { get; set; }

		//COST - float - MaxLength 0
		[Column("COST")]
		public double? COST { get; set; }

		//TEST - varchar - MaxLength 10
		[Column("TEST")]
		[MaxLength(10, ErrorMessage = "TEST cannot exceed 10 characters.")]
		public string? TEST { get; set; }

		//BOARDCALIPER - float - MaxLength 0
		[Column("BOARDCALIPER")]
		public double? BOARDCALIPER { get; set; }

		//FLUTE - varchar - MaxLength 10
		[Column("FLUTE")]
		[MaxLength(10, ErrorMessage = "FLUTE cannot exceed 10 characters.")]
		public string? FLUTE { get; set; }

		//COLOR - varchar - MaxLength 10
		[Column("COLOR")]
		[MaxLength(10, ErrorMessage = "COLOR cannot exceed 10 characters.")]
		public string? COLOR { get; set; }

		//ADHESIVE - varchar - MaxLength 10
		[Column("ADHESIVE")]
		[MaxLength(10, ErrorMessage = "ADHESIVE cannot exceed 10 characters.")]
		public string? ADHESIVE { get; set; }

		//PROCESSCODE1 - varchar - MaxLength 10
		[Column("PROCESSCODE1")]
		[MaxLength(10, ErrorMessage = "PROCESSCODE1 cannot exceed 10 characters.")]
		public string? PROCESSCODE1 { get; set; }

		//PROCESSCODE2 - varchar - MaxLength 10
		[Column("PROCESSCODE2")]
		[MaxLength(10, ErrorMessage = "PROCESSCODE2 cannot exceed 10 characters.")]
		public string? PROCESSCODE2 { get; set; }

		//PROCESSCODE3 - varchar - MaxLength 10
		[Column("PROCESSCODE3")]
		[MaxLength(10, ErrorMessage = "PROCESSCODE3 cannot exceed 10 characters.")]
		public string? PROCESSCODE3 { get; set; }

		//PROCESSCODE4 - varchar - MaxLength 10
		[Column("PROCESSCODE4")]
		[MaxLength(10, ErrorMessage = "PROCESSCODE4 cannot exceed 10 characters.")]
		public string? PROCESSCODE4 { get; set; }

		//LINER1 - varchar - MaxLength 12
		[Column("LINER1")]
		[MaxLength(30, ErrorMessage = "LINER1 cannot exceed 30 characters.")]
		public string? LINER1 { get; set; }

		//MEDIUM1 - varchar - MaxLength 12
		[Column("MEDIUM1")]
		[MaxLength(30, ErrorMessage = "MEDIUM1 cannot exceed 30 characters.")]
		public string? MEDIUM1 { get; set; }

		//LINER2 - varchar - MaxLength 12
		[Column("LINER2")]
		[MaxLength(30, ErrorMessage = "LINER2 cannot exceed 30 characters.")]
		public string? LINER2 { get; set; }

		//MEDIUM2 - varchar - MaxLength 12
		[Column("MEDIUM2")]
		[MaxLength(30, ErrorMessage = "MEDIUM2 cannot exceed 30 characters.")]
		public string? MEDIUM2 { get; set; }

		//LINER3 - varchar - MaxLength 12
		[Column("LINER3")]
		[MaxLength(30, ErrorMessage = "LINER3 cannot exceed 30 characters.")]
		public string? LINER3 { get; set; }

		//MEDIUM3 - varchar - MaxLength 12
		[Column("MEDIUM3")]
		[MaxLength(30, ErrorMessage = "MEDIUM3 cannot exceed 30 characters.")]
		public string? MEDIUM3 { get; set; }

		//LINER4 - varchar - MaxLength 12
		[Column("LINER4")]
		[MaxLength(30, ErrorMessage = "LINER4 cannot exceed 30 characters.")]
		public string? LINER4 { get; set; }

		//LINER1_2 - varchar - MaxLength 12
		[Column("LINER1_2")]
		[MaxLength(30, ErrorMessage = "LINER1_2 cannot exceed 30 characters.")]
		public string? LINER1_2 { get; set; }

		//MEDIUM1_2 - varchar - MaxLength 12
		[Column("MEDIUM1_2")]
		[MaxLength(30, ErrorMessage = "MEDIUM1_2 cannot exceed 30 characters.")]
		public string? MEDIUM1_2 { get; set; }

		//LINER2_2 - varchar - MaxLength 12
		[Column("LINER2_2")]
		[MaxLength(30, ErrorMessage = "LINER2_2 cannot exceed 30 characters.")]
		public string? LINER2_2 { get; set; }

		//MEDIUM2_2 - varchar - MaxLength 12
		[Column("MEDIUM2_2")]
		[MaxLength(30, ErrorMessage = "MEDIUM2_2 cannot exceed 30 characters.")]
		public string? MEDIUM2_2 { get; set; }

		//LINER3_2 - varchar - MaxLength 12
		[Column("LINER3_2")]
		[MaxLength(30, ErrorMessage = "LINER3_2 cannot exceed 30 characters.")]
		public string? LINER3_2 { get; set; }

		//MEDIUM3_2 - varchar - MaxLength 12
		[Column("MEDIUM3_2")]
		[MaxLength(30, ErrorMessage = "MEDIUM3_2 cannot exceed 30 characters.")]
		public string? MEDIUM3_2 { get; set; }

		//LINER4_2 - varchar - MaxLength 12
		[Column("LINER4_2")]
		[MaxLength(30, ErrorMessage = "LINER4_2 cannot exceed 30 characters.")]
		public string? LINER4_2 { get; set; }

		//CERTIFICATIONCODES - varchar - MaxLength 50 (assumed)
		[Column("CERTIFICATIONCODES")]
		[MaxLength(50)]
		public string? CERTIFICATIONCODES { get; set; }

		//PREPRINTCODE - varchar - MaxLength 20 (assumed)
		[Column("PREPRINTCODE")]
		[MaxLength(255, ErrorMessage = "PREPRINTCODE cannot exceed 255 characters.")]
		public string? PREPRINTCODE { get; set; }

		//PARENTGRADEID - varchar - MaxLength 30 (assumed)
		[Column("PARENTGRADEID")]
		[MaxLength(50, ErrorMessage = "PARENTGRADEID cannot exceed 50 characters.")]
		public string? PARENTGRADEID { get; set; }

		//ECTVALUE - int - MaxLength 0
		[Column("ECTVALUE")]
		public int? ECTVALUE { get; set; }
	}
}