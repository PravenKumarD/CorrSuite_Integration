using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace datamodel.Models;
[Table("TEST_TABLE")]
public partial class TestTable
{
	//Description - char - MaxLength 50
	[Column("Description")]
	public char? Description { get; set; }

}
