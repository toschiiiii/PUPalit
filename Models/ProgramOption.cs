namespace PUPalit.Models;

public static class ProgramOption
{

    public static readonly Dictionary<string, string[]> ProgramsByCollege = new()
    {
       
        ["College of Accountancy and Finance"] =
        [
            "Bachelor of Science in Accountancy",
            "Bachelor of Science in Management Accounting"
        ],
        ["College of Architecture, Design and the Built Environment"] =
        [
            "Bachelor of Science in Architecture",
            "Bachelor of Science in Interior Design",
            "Bachelor of Science in Environmental Planning"
        ],
        ["College of Arts and Letters "] =
        [
            "Bachelor of Arts in English Language Studies",
            "Batsilyer ng Artes sa Filipinolohiya",
            "Bachelor of Arts in Literary and Cultural Studies",
            "Bachelor of Arts in Philosophy",
            "Bachelor of Performing Arts major in Theater Arts"
        ],
        ["College of Business Administration "] =
        [
            "Bachelor of Science in Business Administration Major in Financial Management",
            "Bachelor of Science in Business Administration major in Human Resource Management",
            "Bachelor of Science in Business Administration major in Marketing Management",
            "Bachelor of Science in Entrepreneurship",
            "Bachelor of Science in Office Administration"
        ],
        ["College of Communication"] =
        [
            "Bachelor in Advertising and Public Relations",
            "Bachelor of Arts in Broadcasting",
            "Bachelor of Arts in Communication Research",
            "Bachelor of Arts in Journalism"
        ],
        ["College of Computer Information and Sciences"] =
        [
            "Bachelor of Science in Computer Science",
            "Bachelor of Science in Information Technology"
        ],
        ["College of Education"] =
        [
            "Bachelor of Technology and Livelihood Education (BTLEd) major in Home Economics",
            "Bachelor of Technology and Livelihood Education (BTLEd) major in Industrial Arts",
            "Bachelor of Technology and Livelihood Education (BTLEd) major in Information and Communication Technology",
            "Bachelor of Library and Information Science",
            "Bachelor of Secondary Education (BSEd) major in English",
            "Bachelor of Secondary Education (BSEd) major in Filipino",
            "Bachelor of Secondary Education (BSEd) major in Mathematics",
            "Bachelor of Secondary Education (BSEd) major in Science",
            "Bachelor of Secondary Education (BSEd) major in Social Studies",
            "Bachelor of Elementary Education",
            "Bachelor of Early Childhood Education"
        ],
        ["College of Engineering"]  =
        [
            "Bachelor of Science in Civil Engineering",
            "Bachelor of Science in Computer Engineering",
            "Bachelor of Science in Electrical Engineering",
            "Bachelor of Science in Electronics Engineering",
            "Bachelor of Science in Industrial Engineering",
            "Bachelor of Science in Mechanical Engineering",
            "Bachelor of Science in Railway Engineering "
        ],
        ["College of Human Kinetics "] =
        [
            "Bachelor of Science in Physical Education",
            "Bachelor of Science in Exercises and Sports"
        ],
        ["College of Political Science and Public Administration"] =
        [
            "Bachelor of Public Administration",
            "Bachelor of Arts in International Studies",
            "Bachelor of Arts in Political Economy",
            "Bachelor of Arts in Political Science"
        ],
        ["College of Social Sciences and Development"] =
        [
            "Bachelor of Arts in Sociology",
            "Bachelor of Science in Economics",
            "Bachelor of Arts in History",
            "Bachelor of Arts in Philippine Studies",
            "Bachelor of Science in Psychology",
            "Bachelor in Human Services",
            "Bachelor of Science in Social Work"
        ],
        ["College of Science"] =
        [
            "Bachelor of Science Food Technology",
            "Bachelor of Science in Applied Mathematics",
            "Bachelor of Science in Biology",
            "Bachelor of Science in Chemistry",
            "Bachelor of Science in Mathematics",
            "Bachelor of Science in Nutrition and Dietetics",
            "Bachelor of Science in Physics",
            "Bachelor of Science in Statistics"
        ],
        ["College of Tourism, Hospitality and Transportation Management"] =
        [
            "Bachelor of Science in Hospitality Management",
            "Bachelor of Science in Tourism Management",
            "Bachelor of Science in Transportation Management"
        ],
        ["Institute of Techonology"] =
        [
            "Diploma in Civil Engineering Technology",
            "Diploma in Computer Engineering Technology",
            "Diploma in Electrical Engineering Technology",
            "Diploma in Electronics Engineering Technology",
            "Diploma in Information Communication Technology",
            "Diploma in Mechanical Engineering Technology",
            "Diploma in Office Management Technology",
            "Diploma in Railway Engineering Technology"
        ]
    };

    public static IEnumerable<string> Colleges => ProgramsByCollege.Keys;

    public static bool IsValid(string? college, string? program) =>
        college != null && program != null
        && ProgramsByCollege.TryGetValue(college, out var programs)
        && programs.Contains(program);
}