using System.Xml.Serialization;

namespace corr.app.model;

[XmlRoot("databaseChangeLog", Namespace = "http://www.liquibase.org/xml/ns/dbchangelog")]
public class DatabaseChangeLog
{
    [XmlElement("changeSet")]
    public List<ChangeSet> ChangeSets { get; set; }
}

public class ChangeSet
{
    [XmlAttribute("id")]
    public string Id { get; set; }

    [XmlAttribute("author")]
    public string Author { get; set; }

    [XmlAttribute("context")]
    public string Context { get; set; }

    [XmlElement("tagDatabase")]
    public TagDatabase TagDatabase { get; set; }

    [XmlElement("sqlFile")]
    public List<SqlFile> SqlFiles { get; set; }

    [XmlElement("rollback")]
    public Rollback Rollback { get; set; }
}

public class TagDatabase
{
    [XmlAttribute("tag")]
    public string Tag { get; set; }
}

public class SqlFile
{
    [XmlAttribute("path")]
    public string Path { get; set; }

    [XmlAttribute("splitStatements")]
    public bool SplitStatements { get; set; }

    [XmlAttribute("stripComments")]
    public bool StripComments { get; set; }
}

public class Rollback
{
    [XmlElement("sqlFile")]
    public SqlFile SqlFile { get; set; }
}