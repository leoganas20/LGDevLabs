namespace LGDevLabs.Web.Data;

public record Service(string Slug, string Group, string Title, string Summary, string Includes);

public record Need(string Title, string Text, string Image, string ImageAlt, string LinkText, string Link);

public record OngoingClient(string Business, string Place, string Building, string Stage);

public record Package(
    string Name,
    string? Price,
    string PriceNote,
    string? Timeline,
    string Summary,
    IReadOnlyList<string> Includes)
{
    /// <summary>Used in links, for example contact?package=website-in-a-week.</summary>
    public string Slug => Name.ToLowerInvariant().Replace(" ", "-");

    /// <summary>The matching choice in <see cref="SiteData.ProjectTypes"/>.</summary>
    public string ProjectType => SiteData.ProjectTypes.Contains(Name) ? Name
        : Name.Contains("design", StringComparison.OrdinalIgnoreCase) ? "Web or graphic design"
        : "Website";

    public string PriceText => Price is null ? "Price by written quote" : $"{Price} {PriceNote}";
}

public record Faq(string Question, string Answer);

public static class SiteData
{
    public const string Email = "leo@lgdevlabs.com";
    // Web3Forms delivers the contact form by email. Its access key is in wwwroot/appsettings.json.
    public const string FormEndpoint = "https://api.web3forms.com/submit";
    // The public hCaptcha site key Web3Forms gives to all free accounts. hCaptcha must also be on in the Web3Forms dashboard.
    public const string HumanCheckSiteKey = "50b2fe65-b00b-4b9e-ad62-3ba471098be2";
    public const string Instagram = "https://www.instagram.com/lgdevlabs.software/";
    public const string InstagramHandle = "@lgdevlabs.software";
    public const string Facebook = "https://www.facebook.com/people/LGDevLabs/61573097773055/";

    public static readonly IReadOnlyList<Service> Services =
    [
        new("websites", "Build", "Websites",
            "A fast site that looks right on every phone, is easy to find on Google and shows people why to choose you.",
            "Design, build, hosting setup, contact form, basic SEO"),
        new("web-applications", "Build", "Web applications",
            "Bookings, customer portals, dashboards and reports, shaped around the way you already work.",
            "Accounts and logins, admin dashboards, reports, integrations"),
        new("mobile-apps", "Build", "Mobile apps",
            "Android and iOS apps that keep your business one tap away for customers and staff.",
            "App design, accounts and logins, connection to your website, store release"),
        new("web-design", "Design", "Web design",
            "See your pages before they're built, click through them, and change what you don't like.",
            "Page designs, clickable prototype, design revisions"),
        new("graphic-design", "Design", "Canva and graphic design",
            "Logos, social posts, pitch decks and print that all match, in Canva and Figma files your team can edit.",
            "Brand kit, social templates, presentations"),
        new("modernize", "Modernize", "System modernization",
            "Old software moved to something modern, one step at a time, while your business keeps running.",
            "Code review, step-by-step rebuild, data migration"),
    ];

    public static readonly IReadOnlyList<Need> Needs =
    [
        new("Help new customers find you",
            "People look you up before they visit. Give them a website that shows what you do, where you are and how to reach you.",
            "images/need-website.jpg", "A barista pouring coffee by hand",
            "See the website package", "pricing"),
        new("Keep your work in one place",
            "Stop chasing spreadsheets, paper and chat messages. Put bookings, customers and reports in one system your whole team can use.",
            "images/need-system.jpg", "A small team working around a table with notebooks and a laptop",
            "About web applications", "services"),
        new("Put your business on their phone",
            "Give customers or staff an app they can open anywhere, connected to your website or system.",
            "images/need-app.jpg", "Hands using a phone next to a laptop and a coffee",
            "About mobile apps", "services"),
    ];

    public static readonly IReadOnlyList<(string Day, int Span, string Title, string Text)> WeekPlan =
    [
        ("Day 1", 1, "Brief", "We talk about your business and your customers. You send your logo, text and photos."),
        ("Day 2", 1, "Design", "You see your new home page and tell us what to change."),
        ("Days 3 to 5", 3, "Build", "We build every page for phones and computers, add your contact form, and send you a private link to look around."),
        ("Day 6", 1, "Review", "You try it on your own phone. We fix what you want changed."),
        ("Day 7", 1, "Launch", "Your site goes live on your own domain, ready for customers."),
    ];

    // Projects in progress, shown on the Clients page. The section stays hidden while this list is empty.
    // List real clients only. If one prefers not to be named, describe them, for example "A restaurant".
    // Example: new("Business name", "City", "Website with online booking", "In design"),
    public static readonly IReadOnlyList<OngoingClient> OngoingClients =
    [
    ];

    // A null price shows "Price by written quote". To publish a price, replace null with it, for example "$499".
    // A null timeline means custom work: no timeline is shown anywhere until it's agreed in the quote.
    public static readonly IReadOnlyList<Package> Packages =
    [
        new("Website in a week",
            null, "one-time",
            "Live in 7 days",
            "A complete, professional website for a business that needs to be online soon.",
            [
                "Up to 5 pages, designed for your brand",
                "Looks right on phones, tablets and desktops",
                "Contact form that sends inquiries to your email",
                "Basic Google setup so customers can find you",
                "Connected to your own domain",
            ]),
        new("Web application",
            null, "starting price",
            "Usually 4 to 12 weeks",
            "A system made for the way you work, from online bookings to a full dashboard.",
            [
                "Discovery call and written plan",
                "Designs you approve before we build",
                "Accounts, roles and an admin dashboard",
                "Reports and integrations with your tools",
                "Weekly progress previews",
            ]),
        new("Mobile app",
            null, "starting price",
            "Usually 6 to 14 weeks",
            "Your business as an app on Android and iOS, connected to your website or system.",
            [
                "App design for Android and iOS",
                "Designs you approve before we build",
                "Accounts and logins for your users",
                "Release to Google Play and the App Store",
                "Connected to your web system",
            ]),
        new("Custom website",
            null, "starting price",
            null,
            "For a business that needs more than a standard site, planned around your pages, content and features.",
            [
                "As many pages as your business needs",
                "A design made only for your brand",
                "Extra features, such as online booking",
                "Designs you approve before we build",
                "Looks right on phones, tablets and desktops",
            ]),
        new("Custom digital design",
            null, "starting price",
            null,
            "Graphics that match your brand everywhere people see it, from your logo to your social posts.",
            [
                "Logo and brand kit",
                "Social media posts and templates",
                "Presentations and print designs",
                "Web and app page designs",
                "Canva and Figma files your team can edit",
            ]),
    ];

    public static readonly IReadOnlyList<Faq> Faqs =
    [
        new("Do you work with clients outside the Philippines?",
            "Yes. We work remotely with clients worldwide and keep you updated with preview links and regular calls."),
        new("What do I need to get started?",
            "Your logo, the text you want on the site and any photos. If you don't have these yet, we can help with design and copy."),
        new("Can my website really be live in a week?",
            "For the Website in a week package, yes, as long as we have your content on day 1 and your feedback within a day at each step."),
        new("What if I need something that isn't listed?",
            "Send us a message describing it. Most of our work is custom, and we'll reply with a plan and a quote."),
    ];

    public static readonly IReadOnlyList<string> ProjectTypes =
    [
        "Website",
        "Web application",
        "Mobile app",
        "Web or graphic design",
        "System modernization",
        "Something else",
    ];
}
