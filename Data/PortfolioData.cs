/* -------------------------------------------------------------------------- */
/*  Single source of truth for the portfolio                                  */
/*                                                                            */
/*  Everything on the website is rendered from this file. To update content,  */
/*  edit the values below — no component changes are required.                */
/*                                                                            */
/*  Mirrors the approved content model 1:1. Every string, URL and date on the */
/*  site comes from PortfolioData.Content.                                    */
/* -------------------------------------------------------------------------- */

namespace AbhishekKamat.Portfolio.Data;

public sealed record Profile(
    string Name,
    string Role,
    string Location,
    string Email,
    string Phone,
    string PhoneHref,
    string GitHub,
    string LinkedIn,
    string ResumeUrl,
    string ResumeFileName,
    string Photo,
    string PhotoAlt,
    string Availability,
    string Exploring,
    string HeroIntro,
    IReadOnlyList<string> About);

public sealed record Seo(string Title, string Description, IReadOnlyList<string> Keywords);

public sealed record NavItem(string Label, string Href);

public enum ApproachIcon
{
    Shield,
    Gauge,
    Sparkles,
}

public sealed record ApproachItem(ApproachIcon Icon, string Title, string Description);

public enum SkillIcon
{
    Code,
    Server,
    Database,
    Layers,
    Wrench,
}

public sealed record SkillGroup(string Title, SkillIcon Icon, IReadOnlyList<string> Skills);

public sealed record Experience(
    string Role,
    string Company,
    string? Location,
    string? Type,
    string Start,
    string End,
    bool Current,
    IReadOnlyList<string> Bullets,
    IReadOnlyList<string>? ClientSites,
    IReadOnlyList<string> Tech);

public enum ProjectVisualKind
{
    Chat,
    Recommender,
    Api,
}

public sealed record Project(
    string Slug,
    string Name,
    string Category,
    string Description,
    IReadOnlyList<string> Features,
    string Contribution,
    IReadOnlyList<string> Tech,
    ProjectVisualKind Visual,
    string GitHub,
    string Demo,
    bool Featured = false);

public sealed record Certification(
    string Id,
    string Title,
    string Issuer,
    string Category,
    string? IssueDate = null,
    string? CredentialId = null,
    string? CredentialUrl = null,
    string? Image = null,
    string? Pdf = null,
    IReadOnlyList<string>? Skills = null);

public sealed record Achievement(string Title, string Description, string? Date = null, string? Link = null);

public sealed record Education(
    string Degree,
    string Institution,
    string Location,
    string Period,
    string ScoreLabel,
    string ScoreValue,
    bool Primary = false);

/// <summary>
/// Section heading copy (eyebrow, headline with its italic serif accent, description).
/// TitleBefore + &lt;em&gt;TitleAccent&lt;/em&gt; + TitleAfter.
/// </summary>
public sealed record SectionIntro(
    string Id,
    string Eyebrow,
    string TitleBefore,
    string TitleAccent,
    string TitleAfter = "",
    string? Description = null);

public sealed class PortfolioContent
{
    public required Profile Profile { get; init; }
    public required Seo Seo { get; init; }
    /// <summary>Short role caption shown under the brand name in the logo.</summary>
    public required string LogoCaption { get; init; }
    /// <summary>Short description shown in the footer brand column.</summary>
    public required string FooterBlurb { get; init; }
    /// <summary>Build credit shown in the footer bottom bar.</summary>
    public required string FooterCredit { get; init; }
    /// <summary>Structured-data postal address (schema.org Person.address), matching the approved JSON-LD.</summary>
    public required string AddressLocality { get; init; }
    public required string AddressCountry { get; init; }
    public required IReadOnlyList<NavItem> NavItems { get; init; }
    public required IReadOnlyList<SectionIntro> Sections { get; init; }
    public required IReadOnlyList<ApproachItem> Approach { get; init; }
    public required string AboutFocus { get; init; }
    public required IReadOnlyList<SkillGroup> SkillGroups { get; init; }
    public required IReadOnlyList<Experience> Experiences { get; init; }
    public required IReadOnlyList<Project> Projects { get; init; }
    public required IReadOnlyList<Certification> Certifications { get; init; }
    public required IReadOnlyList<Achievement> Achievements { get; init; }
    public required IReadOnlyList<Education> Education { get; init; }

    public SectionIntro Section(string id) => Sections.First(section => section.Id == id);
}

public static class PortfolioData
{
    public static readonly PortfolioContent Content = new()
    {
        Profile = new Profile(
            Name: "Abhishek Kamat",
            Role: "Backend Software Developer",
            Location: "Patna, India",

            // Contact details (displayed publicly on the site)
            Email: "abhishekkamat142@gmail.com",
            Phone: "+91 96939 64596",
            PhoneHref: "tel:+919693964596",

            // Professional links
            GitHub: "https://github.com/kamat-abhi",
            LinkedIn: "https://www.linkedin.com/in/abhishek-kamat/",

            // Resume file — stored in wwwroot. Replace the PDF and update the name if needed.
            ResumeUrl: "/Abhishek-Kamat-Resume.pdf",
            ResumeFileName: "Abhishek-Kamat-Resume.pdf",

            // Profile photo — add your photo to wwwroot (e.g. wwwroot/profile.jpg)
            // and set this to "/profile.jpg". Leave empty ("") to show the AK monogram instead.
            Photo: "/profile.jpg",
            PhotoAlt: "Portrait of Abhishek Kamat",

            Availability: ".NET Core & Node.js",
            Exploring: "RAG technology & AI",

            HeroIntro:
                "I build RESTful APIs and data-driven features with ASP.NET Core, Node.js and SQL — with a focus on secure authentication, dependable data access, and software that stays stable when people depend on it. I'm currently exploring RAG technology and AI.",

            About:
            [
                "I'm Abhishek Kamat, a backend-focused software developer based in Patna, India. My day-to-day work sits in the .NET ecosystem: at Mectoi Technologies (Oct 2026 – Dec 2026), I was part of a team migrating a legacy ASP.NET application to ASP.NET Core MVC, using Dapper for data access over a stored-procedure-based database, fixing session management and login issues, and implementing password hashing for user credentials. I also worked on-site with client teams at Axis Bank Bihar (Patna) and the Directorate of Urban Development and Housing Department.",
                "Alongside .NET, I build REST APIs with Node.js and Express, and I enjoy adding data-driven features — like the movie recommendation engine I built with Python, Pandas and Scikit-learn. What keeps me interested in backend work is the part users never see: how a request is validated, how data is fetched efficiently, and how a system stays dependable under real use.",
                "I'm now looking for my next opportunity as a backend engineer working with .NET Core and Node.js — someone who can own a system from the database schema and stored procedures through to API design and deployment. I'm also currently exploring RAG (Retrieval-Augmented Generation) technology and AI, and I'm excited about bringing context-aware, intelligent features into backend systems.",
            ]),

        /* ---------------------------------- SEO ---------------------------------- */

        Seo = new Seo(
            Title: "Abhishek Kamat — Backend Software Developer",
            Description:
                "Portfolio of Abhishek Kamat, a backend software developer in Patna, India, building RESTful APIs and data-driven features with ASP.NET Core, Node.js, C# and SQL.",
            Keywords:
            [
                "Abhishek Kamat",
                "Backend Software Developer",
                "Backend Developer",
                "ASP.NET Core",
                ".NET Developer",
                "C# Developer",
                "Node.js Developer",
                "REST API",
                "SQL",
                "MongoDB",
                "Patna",
                "Portfolio",
            ]),

        /// <summary>Structured data (JSON-LD Person.address) — same values the approved site publishes.</summary>
        AddressLocality = "Patna",
        AddressCountry = "IN",

        LogoCaption = "Backend Developer",
        FooterBlurb = "Backend software developer building reliable APIs and data-driven systems from Patna, India.",
        FooterCredit = "Built with ASP.NET Core & Tailwind CSS",

        /* ------------------------------ Navigation ------------------------------- */

        NavItems =
        [
            new NavItem("About", "#about"),
            new NavItem("Skills", "#skills"),
            new NavItem("Experience", "#experience"),
            new NavItem("Projects", "#projects"),
            new NavItem("Certifications", "#certifications"),
            new NavItem("Education", "#education"),
            new NavItem("Contact", "#contact"),
        ],

        /* ----------------------------- Section copy ------------------------------ */

        Sections =
        [
            new SectionIntro(
                Id: "about",
                Eyebrow: "01 — About",
                TitleBefore: "Backend-focused, ",
                TitleAccent: "detail-driven."),
            new SectionIntro(
                Id: "skills",
                Eyebrow: "02 — Skills",
                TitleBefore: "Tools I use to ",
                TitleAccent: "ship.",
                Description:
                    "The languages, frameworks and databases I work with — every item here comes from my professional experience and the projects I've built."),
            new SectionIntro(
                Id: "experience",
                Eyebrow: "03 — Experience",
                TitleBefore: "Where I've ",
                TitleAccent: "built",
                TitleAfter: " and learned.",
                Description:
                    "Hands-on work across backend migration, secure authentication, REST APIs and data-driven features — from a live client project to an internship and a machine-learning training program."),
            new SectionIntro(
                Id: "projects",
                Eyebrow: "04 — Projects",
                TitleBefore: "Things I've ",
                TitleAccent: "built",
                TitleAfter: " end to end.",
                Description:
                    "A real-time chat platform, a machine-learning recommender and a blog backend — each one an opportunity to work through authentication, data modelling and API design."),
            new SectionIntro(
                Id: "certifications",
                Eyebrow: "05 — Certifications",
                TitleBefore: "Certifications & ",
                TitleAccent: "achievements.",
                Description:
                    "Courses and credentials I've completed, organised by category. Where available, each card links out to the credential for verification."),
            new SectionIntro(
                Id: "education",
                Eyebrow: "06 — Education",
                TitleBefore: "Academic ",
                TitleAccent: "foundation.",
                Description:
                    "A B.Tech in Computer Science and Engineering, with consistent academic performance and a steady focus on building real-world systems since."),
            new SectionIntro(
                Id: "contact",
                Eyebrow: "07 — Contact",
                TitleBefore: "Let's build something ",
                TitleAccent: "reliable.",
                Description:
                    "Have a role, project or problem that needs a backend-minded developer? Send a message or reach out directly — I'll get back to you."),
        ],

        /* -------------------------------- About ---------------------------------- */

        Approach =
        [
            new ApproachItem(
                ApproachIcon.Shield,
                "Secure by default",
                "I've implemented password hashing for stored credentials and built JWT-based authentication flows in my projects."),
            new ApproachItem(
                ApproachIcon.Gauge,
                "Performance users feel",
                "From optimizing user-profile load performance to stabilizing session handling, I look for the friction that slows people down."),
            new ApproachItem(
                ApproachIcon.Sparkles,
                "Data into decisions",
                "I've used Python and machine learning to preprocess data, engineer similarity features and rank useful recommendations."),
        ],

        AboutFocus = "REST APIs · Secure authentication · Data-driven features",

        /* -------------------------------- Skills --------------------------------- */

        SkillGroups =
        [
            new SkillGroup(
                "Programming Languages",
                SkillIcon.Code,
                ["C#", "C/C++", "JavaScript", "TypeScript", "SQL (Stored Procedures)", "Python"]),
            new SkillGroup(
                "Backend Development",
                SkillIcon.Server,
                [
                    "ASP.NET Core",
                    "MVC",
                    "Node.js",
                    "Express.js",
                    "RESTful APIs",
                    "JWT Authentication",
                    "Dapper",
                    "Prisma (ORM)",
                ]),
            new SkillGroup(
                "Databases",
                SkillIcon.Database,
                ["MongoDB", "MySQL", "PostgreSQL"]),
            new SkillGroup(
                "Frameworks & Technologies",
                SkillIcon.Layers,
                ["React.js", "Tailwind CSS", "Socket.IO", "Pandas", "Scikit-learn"]),
            new SkillGroup(
                "Developer Tools",
                SkillIcon.Wrench,
                ["Git", "GitHub", "Jupyter Notebook"]),
        ],

        /* ------------------------------ Experience -------------------------------- */

        Experiences =
        [
            new Experience(
                Role: "Jr. Software Developer",
                Company: "Mectoi Technologies",
                Location: null,
                Type: null,
                Start: "Oct 2026",
                End: "Dec 2026",
                Current: false,
                Bullets:
                [
                    "Migrated the entire project from legacy ASP.NET to ASP.NET Core using MVC.",
                    "Used Dapper for data access over a stored-procedure-based database.",
                    "Fixed session management and login issues, improving application stability and reliability.",
                    "Implemented password hashing to store user credentials securely.",
                    "Enhanced the UI/UX of the application for a smoother and more user-friendly experience.",
                ],
                ClientSites:
                [
                    "Axis Bank Bihar (Patna)",
                    "Directorate of Urban Development and Housing Department",
                ],
                Tech: ["ASP.NET Core", "MVC", "Dapper", "C#", "SQL (Stored Procedures)"]),
            new Experience(
                Role: "Software Intern",
                Company: "Sanity Softwares",
                Location: null,
                Type: "Internship",
                Start: "Dec 2025",
                End: "Jan 2026",
                Current: false,
                Bullets:
                [
                    "Designed and developed responsive frontend UI components using React.js, improving usability across key user-facing pages.",
                    "Built and integrated RESTful APIs with Node.js to support core application features.",
                    "Optimized user profile functionality, improving load performance and overall user experience.",
                ],
                ClientSites: null,
                Tech: ["Node.js", "React.js"]),
            new Experience(
                Role: "Project Trainee — Movie Recommender System",
                Company: "BSPTCL",
                Location: "Patna",
                Type: "Project Training",
                Start: "Jun 2025",
                End: "Jun 2025",
                Current: false,
                Bullets:
                [
                    "Completed a project training program in the IT Department, developing a movie recommender system using Python and machine learning.",
                    "Performed data preprocessing and implemented recommendation algorithms to suggest movies based on user preferences.",
                ],
                ClientSites: null,
                Tech: ["Python"]),
        ],

        /* ------------------------------- Projects --------------------------------- */

        Projects =
        [
            new Project(
                Slug: "chatify",
                Name: "Chatify — Real-Time Chat Application",
                Category: "Real-time · Full-stack",
                Description:
                    "A full-stack real-time chat platform with secure login and signup, instant bidirectional messaging, and REST APIs backed by MongoDB.",
                Features:
                [
                    "JWT-based authentication for secure login and signup",
                    "Instant, bidirectional messaging powered by Socket.IO",
                    "REST APIs backed by MongoDB",
                    "React + Tailwind CSS interface",
                ],
                Contribution:
                    "Built the full stack end to end — React + Tailwind frontend, Express REST APIs on MongoDB, and Socket.IO messaging with JWT authentication.",
                Tech: ["Node.js", "Express.js", "MongoDB", "Socket.IO", "JWT", "React.js", "Tailwind CSS"],
                Visual: ProjectVisualKind.Chat,
                // TODO: add the real URLs when ready. The buttons appear automatically once a link is added.
                GitHub: "",
                Demo: "",
                Featured: true),
            new Project(
                Slug: "movie-recommendation-system",
                Name: "Movie Recommendation System",
                Category: "Machine Learning",
                Description:
                    "A personalized movie recommendation engine that turns user preference data into ranked suggestions using cosine similarity.",
                Features:
                [
                    "Data preprocessing with Python and Pandas",
                    "Engineered similarity features from user preference data",
                    "Cosine similarity ranking of recommendations",
                ],
                Contribution:
                    "Built the recommendation engine and preprocessing workflow with Python, Pandas and Scikit-learn.",
                Tech: ["Python", "Pandas", "Scikit-learn"],
                Visual: ProjectVisualKind.Recommender,
                GitHub: "",
                Demo: ""),
            new Project(
                Slug: "blog-rest-api",
                Name: "Blog REST API",
                Category: "Backend · REST",
                Description:
                    "A scalable RESTful API for a blogging platform with token-based authentication, full CRUD operations, and middleware-driven error handling and validation.",
                Features:
                [
                    "JWT-based authentication and authorization",
                    "CRUD operations for posts, comments and users",
                    "Middleware-based error handling and validation",
                ],
                Contribution:
                    "Developed the API end to end — endpoints for posts, comments and users, JWT auth middleware, and request validation.",
                Tech: ["Node.js", "Express.js", "MongoDB", "JWT"],
                Visual: ProjectVisualKind.Api,
                GitHub: "",
                Demo: ""),
        ],

        /* --------------------------- Certifications ------------------------------- */

        Certifications =
        [
            // Files live in wwwroot/certificates/. Optional fields can be added per certificate.
            new Certification(
                Id: "sanity-technologies-internship",
                Title: "Web Development Internship",
                Issuer: "Sanity Technologies",
                Category: "Internship & Training",
                IssueDate: "16 Jan 2026",
                CredentialId: "ST26-0026",
                CredentialUrl: "https://sanitysoftwares.com/verify",
                Pdf: "/certificates/sanity-technologies-internship.pdf",
                Skills: ["Web Development"]),
            new Certification(
                Id: "nptel-introduction-to-machine-learning",
                Title: "Introduction to Machine Learning",
                Issuer: "NPTEL",
                Category: "Machine Learning",
                IssueDate: "Jul–Sep 2025",
                CredentialId: "NPTEL25CS149S644600689",
                Pdf: "/certificates/introduction-to-machine-learning.pdf",
                Skills: ["Machine Learning"]),
            new Certification(
                Id: "bsptcl-project-training",
                Title: "Project Training — Movie Recommender System",
                Issuer: "BSPTCL",
                Category: "Internship & Training",
                IssueDate: "02 Jul 2025",
                CredentialId: "Letter No. 1622",
                Pdf: "/certificates/bsptcl-project-training.pdf",
                Skills: ["Recommender Systems"]),
            new Certification(
                Id: "ccna-introduction-to-networks",
                Title: "CCNA: Introduction to Networks",
                Issuer: "Cisco Networking Academy",
                Category: "Networking",
                IssueDate: "02 Jun 2025",
                Pdf: "/certificates/introduction-to-networks.pdf",
                Skills: ["Networking", "IP Addressing", "Ethernet", "OSI Model", "Network Security"]),
            new Certification(
                Id: "nptel-cloud-computing",
                Title: "Cloud Computing",
                Issuer: "NPTEL",
                Category: "Cloud Computing",
                IssueDate: "Jan–Apr 2025",
                CredentialId: "NPTEL25CS11S1054401937",
                Pdf: "/certificates/cloud-computing.pdf",
                Skills: ["Cloud Computing"]),
            new Certification(
                Id: "python-essentials-1",
                Title: "Python Essentials 1",
                Issuer: "Cisco Networking Academy",
                Category: "Programming",
                IssueDate: "29 Apr 2025",
                Pdf: "/certificates/python-essentials-1.pdf",
                Skills: ["Python 3", "Programming Fundamentals", "Python Standard Library"]),
            new Certification(
                Id: "python-essentials-2",
                Title: "Python Essentials 2",
                Issuer: "Cisco Networking Academy",
                Category: "Programming",
                IssueDate: "29 Apr 2025",
                Pdf: "/certificates/python-essentials-2.pdf",
                Skills: ["Python 3", "Object-Oriented Programming", "Modules & Packages"]),
            new Certification(
                Id: "introduction-to-cybersecurity",
                Title: "Introduction to Cybersecurity",
                Issuer: "Cisco Networking Academy",
                Category: "Cybersecurity",
                IssueDate: "25 Nov 2022",
                Pdf: "/certificates/introduction-to-cybersecurity.pdf",
                Skills: ["Cybersecurity Basics", "Cyber Threats", "Online Safety"]),
        ],

        /// <summary>
        /// Optional achievements shown under the certificate grid.
        /// Add entries (e.g. awards, rankings, notable milestones) and the block appears.
        /// Example: new Achievement("NPTEL Discipline Star", "Awarded for consistent weekly performance.", "2026", "https://...")
        /// Leave empty to hide the block.
        /// </summary>
        Achievements = [],

        /* ------------------------------- Education -------------------------------- */

        Education =
        [
            new Education(
                Degree: "B.Tech in Computer Science and Engineering",
                Institution: "Rashtrakavi Ramdhari Singh Dinkar College of Engineering",
                Location: "Begusarai",
                Period: "2022 — 2026",
                ScoreLabel: "CGPA",
                ScoreValue: "7.81 / 10",
                Primary: true),
            new Education(
                Degree: "Class XII (CBSE)",
                Institution: "Jawahar Navodaya Vidyalaya Bikram",
                Location: "Patna",
                Period: "2019 — 2021",
                ScoreLabel: "Percentage",
                ScoreValue: "76.2%"),
            new Education(
                Degree: "Class X (CBSE)",
                Institution: "Jawahar Navodaya Vidyalaya Bikram",
                Location: "Patna",
                Period: "2018 — 2019",
                ScoreLabel: "Percentage",
                ScoreValue: "76.6%"),
        ],
    };
}
