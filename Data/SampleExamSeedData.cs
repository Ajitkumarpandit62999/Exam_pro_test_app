using Microsoft.EntityFrameworkCore;
using TCSOnlineExamPortal.Models;
using TCSOnlineExamPortal.Models.Enums;

namespace TCSOnlineExamPortal.Data;

public static class SampleExamSeedData
{
    private static readonly string[] ProgrammingTopics =
    {
        "C# Fundamentals", "JavaScript Core", "Java OOP", "C Programming",
        "React", "MERN Stack", "MEAN Stack", "Spring Boot", "SQL for Developers", "Programming Debugging"
    };

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await RemoveOldSampleDataAsync(db);

        if (await db.Exams.AnyAsync(x => x.ExamTitle.StartsWith("Programming Mock")))
        {
            return;
        }

        var subjects = new List<Subject>();
        foreach (var topic in ProgrammingTopics)
        {
            var subject = await db.Subjects.FirstOrDefaultAsync(x => x.SubjectName == topic);
            if (subject is null)
            {
                subject = new Subject { SubjectName = topic, Description = $"Programming MCQs for {topic}." };
                db.Subjects.Add(subject);
            }
            subjects.Add(subject);
        }
        await db.SaveChangesAsync();

        for (var i = 0; i < subjects.Count; i++)
        {
            var difficulty = i switch
            {
                < 3 => DifficultyLevel.Easy,
                < 7 => DifficultyLevel.Medium,
                _ => DifficultyLevel.Hard
            };

            var exam = new Exam
            {
                SubjectId = subjects[i].SubjectId,
                ExamTitle = $"Programming Mock {i + 1:00} - {subjects[i].SubjectName}",
                Description = "Programming-only MCQ exam for coding interview practice.",
                DurationInMinutes = 35,
                TotalMarks = 10,
                PassingMarks = 6,
                NegativeMarkingEnabled = true,
                AllowedTabSwitchCount = 3,
                IsActive = true,
                AllowMultipleAttempts = false
            };

            db.Exams.Add(exam);
            await db.SaveChangesAsync();
            db.Questions.AddRange(CreateTopicQuestions(subjects[i], exam.ExamId, difficulty, false));
        }

        foreach (var subject in subjects)
        {
            db.Questions.AddRange(CreateTopicQuestions(subject, null, DifficultyLevel.Easy, true).Take(2));
            db.Questions.AddRange(CreateTopicQuestions(subject, null, DifficultyLevel.Medium, true).Take(2));
            db.Questions.AddRange(CreateTopicQuestions(subject, null, DifficultyLevel.Hard, true).Take(2));
        }

        await db.SaveChangesAsync();
    }

    private static async Task RemoveOldSampleDataAsync(ApplicationDbContext db)
    {
        var oldTitles = new[] { "Aptitude Practice Set", "Reasoning Practice Set", "Verbal Practice Set", "Scenario Based Set", "Mixed Mock Exam Set" };
        var oldExamIds = await db.Exams
            .Where(x => oldTitles.Any(prefix => x.ExamTitle.StartsWith(prefix)))
            .Select(x => x.ExamId)
            .ToListAsync();

        var oldQuestions = await db.Questions
            .Where(x => (x.ExamId != null && oldExamIds.Contains(x.ExamId.Value)) || (x.IsPracticeQuestion && x.QuestionText.StartsWith("Practice ")))
            .ToListAsync();
        var oldQuestionIds = oldQuestions.Select(x => x.QuestionId).ToList();

        var oldAttemptIds = await db.StudentExamAttempts
            .Where(x => oldExamIds.Contains(x.ExamId))
            .Select(x => x.AttemptId)
            .ToListAsync();

        db.CheatingLogs.RemoveRange(await db.CheatingLogs.Where(x => oldAttemptIds.Contains(x.AttemptId)).ToListAsync());
        db.Results.RemoveRange(await db.Results.Where(x => oldAttemptIds.Contains(x.AttemptId)).ToListAsync());
        db.StudentAnswers.RemoveRange(await db.StudentAnswers.Where(x => oldQuestionIds.Contains(x.QuestionId) || oldAttemptIds.Contains(x.AttemptId)).ToListAsync());
        db.StudentExamAttempts.RemoveRange(await db.StudentExamAttempts.Where(x => oldAttemptIds.Contains(x.AttemptId)).ToListAsync());
        db.PracticeAnswers.RemoveRange(await db.PracticeAnswers.Where(x => oldQuestionIds.Contains(x.QuestionId)).ToListAsync());
        await db.SaveChangesAsync();

        db.Questions.RemoveRange(oldQuestions);

        var oldExams = await db.Exams.Where(x => oldExamIds.Contains(x.ExamId)).ToListAsync();
        db.Exams.RemoveRange(oldExams);
        await db.SaveChangesAsync();
    }

    private static IEnumerable<Question> CreateTopicQuestions(Subject subject, int? examId, DifficultyLevel difficulty, bool isPractice)
    {
        return subject.SubjectName switch
        {
            "C# Fundamentals" => CSharp(subject.SubjectId, examId, difficulty, isPractice),
            "JavaScript Core" => JavaScript(subject.SubjectId, examId, difficulty, isPractice),
            "Java OOP" => Java(subject.SubjectId, examId, difficulty, isPractice),
            "C Programming" => C(subject.SubjectId, examId, difficulty, isPractice),
            "React" => React(subject.SubjectId, examId, difficulty, isPractice),
            "MERN Stack" => Mern(subject.SubjectId, examId, difficulty, isPractice),
            "MEAN Stack" => Mean(subject.SubjectId, examId, difficulty, isPractice),
            "Spring Boot" => SpringBoot(subject.SubjectId, examId, difficulty, isPractice),
            "SQL for Developers" => Sql(subject.SubjectId, examId, difficulty, isPractice),
            _ => Debugging(subject.SubjectId, examId, difficulty, isPractice)
        };
    }

    private static IEnumerable<Question> CSharp(int s, int? e, DifficultyLevel d, bool p) => new[]
    {
        Q(s,e,d,p,"Which keyword creates an asynchronous method in C#?","async","await","yield","lock","A","The async modifier enables await inside the method."),
        Q(s,e,d,p,"Which type stores key-value pairs in C#?","List<T>","Dictionary<TKey,TValue>","Queue<T>","Stack<T>","B","Dictionary stores values by key."),
        Q(s,e,d,p,"What does LINQ stand for?","Language Integrated Query","Linked Internal Queue","Local Indexed Query","Logical Input Query","A","LINQ means Language Integrated Query."),
        Q(s,e,d,p,"Which access modifier allows access only inside the same class?","public","protected","private","internal","C","private restricts access to the declaring type."),
        Q(s,e,d,p,"Which method is called when an object is created?","Finalizer","Constructor","Destructor","Indexer","B","A constructor initializes a new object."),
        Q(s,e,d,p,"Which interface is commonly used for dependency injection collections?","IEnumerable<T>","IDisposable","ICloneable","IFormFile","A","IEnumerable<T> represents a sequence of values."),
        Q(s,e,d,p,"What does nullable reference type checking help prevent?","SQL injection","Null reference bugs","Port conflicts","CSS errors","B","It warns when null may be assigned or dereferenced."),
        Q(s,e,d,p,"Which EF Core method persists changes?","UpdateDatabase","SaveChangesAsync","CommitNow","ExecuteSave","B","SaveChangesAsync writes tracked changes to the database."),
        Q(s,e,d,p,"Which file configures services in modern ASP.NET Core?","Startup.xml","Program.cs","web.config only","Index.cshtml","B","Program.cs hosts service and middleware configuration."),
        Q(s,e,d,p,"Which keyword handles exceptions?","catch","select","using","record","A","catch handles exceptions thrown in try blocks.")
    };

    private static IEnumerable<Question> JavaScript(int s, int? e, DifficultyLevel d, bool p) => new[]
    {
        Q(s,e,d,p,"Which declaration is block scoped?","var","let","function","this","B","let and const are block scoped."),
        Q(s,e,d,p,"What does Promise represent?","A CSS rule","Future async result","A loop","A database table","B","A Promise represents completion or failure of async work."),
        Q(s,e,d,p,"Which operator checks value and type?","==","=","===","!=","C","=== performs strict equality."),
        Q(s,e,d,p,"Which method converts JSON text to an object?","JSON.parse","JSON.stringify","Object.json","parse.JSON","A","JSON.parse parses JSON text."),
        Q(s,e,d,p,"Which array method creates a new transformed array?","map","forEach","push","pop","A","map returns a new array."),
        Q(s,e,d,p,"What is closure?","CSS scope","Function with remembered lexical scope","Database lock","React component","B","A closure retains access to its lexical environment."),
        Q(s,e,d,p,"Which keyword waits for a Promise inside async function?","wait","await","pause","yieldonly","B","await pauses until a Promise settles."),
        Q(s,e,d,p,"What is NaN?","Not a Number","New Array Node","Native App Name","Null and None","A","NaN represents an invalid numeric result."),
        Q(s,e,d,p,"Which API selects one DOM element?","querySelector","selectAll","getMany","findCss","A","querySelector returns the first matching element."),
        Q(s,e,d,p,"Which value is falsy?","[]","{}","0","'false'","C","0 is falsy in JavaScript.")
    };

    private static IEnumerable<Question> Java(int s, int? e, DifficultyLevel d, bool p) => new[]
    {
        Q(s,e,d,p,"Which keyword creates inheritance in Java?","extends","inherits",":","base","A","Java uses extends for class inheritance."),
        Q(s,e,d,p,"Which collection prevents duplicate elements?","List","Set","Map","Queue","B","Set stores unique elements."),
        Q(s,e,d,p,"Which method starts a Java application?","start","main","run","execute","B","public static void main is the entry point."),
        Q(s,e,d,p,"Which keyword prevents overriding?","static","final","volatile","native","B","final can prevent overriding."),
        Q(s,e,d,p,"Which exception type is checked at compile time?","IOException","NullPointerException","ArithmeticException","ArrayIndexOutOfBoundsException","A","IOException is a checked exception."),
        Q(s,e,d,p,"Which interface enables sorting custom objects?","Runnable","Comparable","Serializable","AutoCloseable","B","Comparable defines compareTo."),
        Q(s,e,d,p,"Which package contains ArrayList?","java.io","java.net","java.util","java.sql","C","ArrayList is in java.util."),
        Q(s,e,d,p,"What is JVM?","Java Variable Map","Java Virtual Machine","Joint View Model","Java Vendor Module","B","JVM runs Java bytecode."),
        Q(s,e,d,p,"Which keyword creates an interface implementation?","implements","extends","uses","with","A","Classes implement interfaces."),
        Q(s,e,d,p,"Which block always runs after try/catch?","finally","final","finish","close","A","finally runs after try/catch flow.")
    };

    private static IEnumerable<Question> C(int s, int? e, DifficultyLevel d, bool p) => new[]
    {
        Q(s,e,d,p,"Which function prints output in C?","cout","printf","print","Console.WriteLine","B","printf prints formatted output."),
        Q(s,e,d,p,"Which operator gets address of a variable?","*","&","%","#","B","& returns the address."),
        Q(s,e,d,p,"Which header declares malloc?","stdio.h","stdlib.h","string.h","math.h","B","malloc is declared in stdlib.h."),
        Q(s,e,d,p,"What does \\0 mark in a C string?","Space","String terminator","New line","Pointer","B","C strings end with null terminator."),
        Q(s,e,d,p,"Which loop runs at least once?","for","while","do while","foreach","C","do while checks condition after body."),
        Q(s,e,d,p,"Which keyword exits a loop immediately?","continue","break","returnonly","skip","B","break exits the loop."),
        Q(s,e,d,p,"What is a pointer?","Variable storing address","Array only","Function only","Constant string","A","A pointer stores a memory address."),
        Q(s,e,d,p,"Which format specifier is used for int?","%f","%s","%d","%c","C","%d prints signed decimal integers."),
        Q(s,e,d,p,"Which function copies strings?","strcpy","copystr","strmove","assign","A","strcpy copies a C string."),
        Q(s,e,d,p,"Which storage class keeps value between calls?","auto","static","extern","register","B","static local variables persist between calls.")
    };

    private static IEnumerable<Question> React(int s, int? e, DifficultyLevel d, bool p) => new[]
    {
        Q(s,e,d,p,"Which hook stores component state?","useRoute","useState","useClass","useHtml","B","useState manages state."),
        Q(s,e,d,p,"What does JSX compile to?","SQL","JavaScript calls","CSS","JSON only","B","JSX compiles to JavaScript."),
        Q(s,e,d,p,"Which hook handles side effects?","useEffect","useMemo","useRef","useId","A","useEffect runs side effects."),
        Q(s,e,d,p,"What should list items have?","name","key","index only","style","B","Keys help React identify list items."),
        Q(s,e,d,p,"Which prop passes child content?","inner","children","content","slotOnly","B","children contains nested elements."),
        Q(s,e,d,p,"Which hook memoizes expensive calculation?","useMemo","useEffect","useState","useReducer","A","useMemo memoizes computed values."),
        Q(s,e,d,p,"What is a controlled input?","Input controlled by React state","Readonly input","CSS input","Server input","A","Its value is driven by state."),
        Q(s,e,d,p,"Which tool commonly creates fast React dev builds?","Vite","Maven","Gradle","NuGet","A","Vite is commonly used for React."),
        Q(s,e,d,p,"Which hook stores mutable value without rerender?","useRef","useState","useEffect","useContext","A","useRef persists mutable values."),
        Q(s,e,d,p,"Which pattern shares global data?","Context","Loop","Tuple","Indexer","A","Context provides shared data to descendants.")
    };

    private static IEnumerable<Question> Mern(int s, int? e, DifficultyLevel d, bool p) => new[]
    {
        Q(s,e,d,p,"What does M in MERN stand for?","MySQL","MongoDB","Maven","Middleware","B","MERN uses MongoDB."),
        Q(s,e,d,p,"Which framework handles server routes in MERN?","Express","React","Node only","Redux","A","Express is the web framework."),
        Q(s,e,d,p,"Which runtime executes JavaScript server-side?","Node.js","MongoDB","React","Nginx","A","Node.js runs JS on the server."),
        Q(s,e,d,p,"Which library builds the UI in MERN?","React","Express","Mongoose","Nodemon","A","React is the frontend library."),
        Q(s,e,d,p,"Which ODM is common for MongoDB in Node?","Entity Framework","Mongoose","Hibernate","Dapper","B","Mongoose maps MongoDB documents."),
        Q(s,e,d,p,"Which HTTP status means created?","200","201","400","500","B","201 means Created."),
        Q(s,e,d,p,"Which middleware parses JSON body in Express?","express.json","body.view","json.router","parse.http","A","express.json parses JSON request bodies."),
        Q(s,e,d,p,"Which token format is common for auth?","JWT","CSV","XML only","PNG","A","JWT is widely used for stateless auth."),
        Q(s,e,d,p,"Which MongoDB structure stores records?","Collection","Table only","Sheet","Queue only","A","Collections contain documents."),
        Q(s,e,d,p,"Which command installs npm packages?","npm install","node build","mongo run","react push","A","npm install installs dependencies.")
    };

    private static IEnumerable<Question> Mean(int s, int? e, DifficultyLevel d, bool p) => new[]
    {
        Q(s,e,d,p,"What does A in MEAN stand for?","Angular","Azure","Apache","Axios","A","MEAN uses Angular."),
        Q(s,e,d,p,"Which language is Angular primarily written with?","TypeScript","C","Java","PHP","A","Angular uses TypeScript."),
        Q(s,e,d,p,"Which Angular construct groups components?","Module","Collection","Package.json only","Servlet","A","NgModule groups Angular pieces."),
        Q(s,e,d,p,"Which directive repeats items?","*ngFor","*ngIf","ngClass","ngModel","A","*ngFor repeats templates."),
        Q(s,e,d,p,"Which directive conditionally renders?","*ngIf","*ngFor","ngStyle","ngSwitchOnly","A","*ngIf conditionally includes content."),
        Q(s,e,d,p,"Which service handles HTTP in Angular?","HttpClient","FetchClient","MongoClient","ExpressClient","A","HttpClient makes HTTP calls."),
        Q(s,e,d,p,"Which backend framework is used in MEAN?","Express","Spring","Django","Laravel","A","MEAN uses Express."),
        Q(s,e,d,p,"Which database is used in MEAN?","MongoDB","PostgreSQL only","SQLite only","Oracle only","A","MEAN uses MongoDB."),
        Q(s,e,d,p,"Which file lists npm dependencies?","package.json","pom.xml","csproj","build.gradle","A","package.json lists Node dependencies."),
        Q(s,e,d,p,"Which Angular CLI command creates a component?","ng generate component","npm component","node component","mongo component","A","Angular CLI uses ng generate component.")
    };

    private static IEnumerable<Question> SpringBoot(int s, int? e, DifficultyLevel d, bool p) => new[]
    {
        Q(s,e,d,p,"Which annotation marks a Spring Boot app entry class?","@SpringBootApplication","@Main","@Boot","@StartApp","A","@SpringBootApplication enables boot configuration."),
        Q(s,e,d,p,"Which annotation creates REST controller?","@RestController","@Repository","@Entity","@BeanOnly","A","@RestController handles REST endpoints."),
        Q(s,e,d,p,"Which annotation maps GET requests?","@GetMapping","@PostMapping","@PutMapping","@DeleteOnly","A","@GetMapping maps HTTP GET."),
        Q(s,e,d,p,"Which file commonly stores app properties?","application.properties","package.json","appsettings.json","index.html","A","Spring Boot reads application.properties/yml."),
        Q(s,e,d,p,"Which dependency provides JPA support?","spring-boot-starter-data-jpa","spring-ui","spring-react","boot-sql-only","A","The JPA starter adds data access support."),
        Q(s,e,d,p,"Which annotation marks a DB entity?","@Entity","@TableOnly","@ModelView","@DocumentOnly","A","@Entity marks a JPA entity."),
        Q(s,e,d,p,"Which tool is common for Java builds?","Maven","npm","NuGet","pip only","A","Maven is common in Spring projects."),
        Q(s,e,d,p,"Which annotation injects dependencies via constructor automatically on one constructor?","No annotation required","@Manual","@InjectOnly","@Static","A","Spring can autowire a single constructor."),
        Q(s,e,d,p,"Which layer contains business logic?","Service","Controller only","Entity only","DTO only","A","Service layer owns business logic."),
        Q(s,e,d,p,"Which status usually means bad request?","400","200","201","204","A","400 is Bad Request.")
    };

    private static IEnumerable<Question> Sql(int s, int? e, DifficultyLevel d, bool p) => new[]
    {
        Q(s,e,d,p,"Which command retrieves rows?","SELECT","UPDATE","DELETE","DROP","A","SELECT reads data."),
        Q(s,e,d,p,"Which clause filters rows before grouping?","WHERE","HAVING","ORDER BY","JOIN","A","WHERE filters source rows."),
        Q(s,e,d,p,"Which join returns matching rows from both tables?","INNER JOIN","LEFT JOIN","CROSS JOIN","FULL JOIN","A","INNER JOIN returns matching rows."),
        Q(s,e,d,p,"Which function counts rows?","COUNT","SUM","AVG","LEN","A","COUNT counts rows/values."),
        Q(s,e,d,p,"Which key uniquely identifies a row?","Primary key","Foreign key","Index only","View","A","Primary key uniquely identifies records."),
        Q(s,e,d,p,"Which clause sorts results?","ORDER BY","GROUP BY","WHERE","SELECT","A","ORDER BY sorts output."),
        Q(s,e,d,p,"Which command changes existing rows?","UPDATE","INSERT","CREATE","ALTER ONLY","A","UPDATE modifies rows."),
        Q(s,e,d,p,"Which command adds new rows?","INSERT","SELECT","DROP","TRUNCATE","A","INSERT adds rows."),
        Q(s,e,d,p,"Which clause filters grouped records?","HAVING","WHERE","FROM","LIMIT ONLY","A","HAVING filters after grouping."),
        Q(s,e,d,p,"Which object improves lookup performance?","Index","Trigger only","Cursor","Synonym","A","Indexes speed lookups.")
    };

    private static IEnumerable<Question> Debugging(int s, int? e, DifficultyLevel d, bool p) => new[]
    {
        Q(s,e,d,p,"Which exception means object reference is null in many languages?","Null reference","Syntax only","Timeout only","Overflow only","A","Null reference errors occur when dereferencing null."),
        Q(s,e,d,p,"What is a breakpoint?","Pause point in debugger","Database row","CSS class","Package","A","Breakpoints pause execution for inspection."),
        Q(s,e,d,p,"Which log level is usually most severe?","Error","Info","Debug","Trace","A","Error represents failures."),
        Q(s,e,d,p,"Which test checks a small unit of code?","Unit test","Load test","Smoke CSS","Manual only","A","Unit tests target small code units."),
        Q(s,e,d,p,"What does stack trace show?","Call path to error","Color palette","DB schema only","Image size","A","Stack traces show call frames."),
        Q(s,e,d,p,"Which issue is caused by two threads updating shared data unsafely?","Race condition","Syntax error","404","Lint only","A","Race conditions come from timing and shared state."),
        Q(s,e,d,p,"Which HTTP status means server error?","500","200","301","204","A","500 indicates server error."),
        Q(s,e,d,p,"Which tool tracks source changes?","Git","Postman only","Figma","Excel","A","Git tracks code changes."),
        Q(s,e,d,p,"Which practice catches regressions early?","Automated tests","Ignoring logs","Manual deploy only","Hardcoding","A","Automated tests catch regressions."),
        Q(s,e,d,p,"Which file often contains environment-specific settings in ASP.NET Core?","appsettings.json","index.css","README only","Program.dll","A","appsettings.json stores configuration.")
    };

    private static Question Q(int subjectId, int? examId, DifficultyLevel difficulty, bool isPractice, string text, string a, string b, string c, string d, string correct, string explanation)
    {
        return new Question
        {
            SubjectId = subjectId,
            ExamId = examId,
            QuestionText = text,
            DifficultyLevel = difficulty,
            OptionA = a,
            OptionB = b,
            OptionC = c,
            OptionD = d,
            CorrectOption = correct,
            Explanation = explanation,
            Marks = 1,
            NegativeMarks = 0.25m,
            IsPracticeQuestion = isPractice
        };
    }
}
