using Microsoft.IdentityModel.Tokens;

namespace corr.integration.ctidb.model;

public partial class Grade
{    
    public ICollection<Gradpapr> Gradpaprs { get; set; } = new List<Gradpapr>();
    public const int DEFAULT_GRADE_LINK = -1;

    public const int DEFAULT_PAPER_GRADE_LINK = -100;
    public const int DEFAULT_BASE_GRADE_LINK = -300;
    public const int MAX_NUMBER_OF_STATIONS = 4;
    public const int DeleteFlag = 1;
    public const int UnDeleteFlag = 0;


    private StationPaperGrades stationPaperGrades;

    public StationPaperGrades StationPaperGrades
    {
        get
        {
            if (stationPaperGrades == null)
                stationPaperGrades = new StationPaperGrades(this.Gradpaprs);

            return stationPaperGrades;
        }
    }

}

public class GradeUsageType
{
    public const int Medium = 1;
    public const int Liner = 0;
}

public class StationPaperGrades
{
    private List<Gradpapr> gradePapers;
    private int size = 0;

    private List<Gradpapr> InitWetEndStation(IEnumerable<Gradpapr> input, short stationIndex)
    {
        List<Gradpapr> stationList = new List<Gradpapr>();
        if (input.IsNullOrEmpty())
        {
            stationList.Add(new Gradpapr
            {
                StationIndex = stationIndex,
                UsageType = GradeUsageType.Liner,
                FluteLink = Flute.UNDEFINEDFLUTE
            });
            stationList.Add(new Gradpapr
            {
                StationIndex = stationIndex,
                UsageType = GradeUsageType.Medium,
                FluteLink = Flute.UNDEFINEDFLUTE
            });
        }
        else
        {
            stationList.AddRange(input);
        }

        return stationList;
    }

    internal StationPaperGrades(IEnumerable<Gradpapr> input)
    {
        gradePapers = new List<Gradpapr>();

        for (short i = 0; i < Grade.MAX_NUMBER_OF_STATIONS; i++)
        {
            var station = input.Where(x => x.StationIndex == i);
            gradePapers.AddRange(InitWetEndStation(station, i));
        }

        size = gradePapers.Count;
    }

    public List<Gradpapr> this[int index]
    {

        get
        {
            List<Gradpapr> tmp = new List<Gradpapr>();

            if (index >= 0 && index <= size - 1)
            {
                tmp = gradePapers.Where(gp => gp.StationIndex == index).OrderBy(gp => gp.UsageType).ToList();
            }

            return (tmp);
        }
    }
}