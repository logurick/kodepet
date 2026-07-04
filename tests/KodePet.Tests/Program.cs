using KodePet.Application;
using KodePet.Domain;

var tests = new List<(string Name, Action Test)>
{
    ("IdleStateService", TestIdleState),
    ("ContextClassifier", TestClassification),
    ("PrivacyFilter", TestPrivacyFilter),
    ("RuleEngine", TestRuleEngine),
    ("AdviceCooldown", TestCooldown)
};

var failed = 0;
foreach (var test in tests)
{
    try
    {
        test.Test();
        Console.WriteLine($"PASS {test.Name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"FAIL {test.Name}: {ex.Message}");
    }
}

return failed == 0 ? 0 : 1;

static void TestIdleState()
{
    var service = new IdleStateService(new MonitoringSettings());
    AssertEqual(ActivityState.Active, service.GetState(TimeSpan.FromSeconds(10)));
    AssertEqual(ActivityState.Idle, service.GetState(TimeSpan.FromSeconds(300)));
    AssertEqual(ActivityState.Away, service.GetState(TimeSpan.FromSeconds(900)));
}

static void TestClassification()
{
    var classifier = new ContextClassifier();
    var context = new WindowContext(1, 10, "Code.exe", null, "main.cs", DateTimeOffset.Now, TimeSpan.Zero);
    var result = classifier.Classify(context);
    AssertEqual("development", result.Category);
}

static void TestPrivacyFilter()
{
    var filter = new PrivacyFilter(new PrivacySettings());
    var context = new WindowContext(1, 10, "chrome.exe", null, "token settings", DateTimeOffset.Now, TimeSpan.Zero);
    var result = filter.Apply(context);
    AssertEqual(true, result.IsSensitive);
    AssertEqual<string?>(null, result.WindowTitle);
}

static void TestRuleEngine()
{
    var engine = new RuleEngine();
    var snapshot = new ContextSnapshot(
        new WindowContext(1, 10, "Code.exe", null, "main.cs", DateTimeOffset.Now.AddMinutes(-60), TimeSpan.FromMinutes(60)),
        new ActivitySnapshot(TimeSpan.FromMinutes(55), TimeSpan.FromMinutes(30), TimeSpan.FromMinutes(25), 1, 1, TimeSpan.Zero, ActivityState.Active),
        new ContextClassification("development", "Visual Studio Code", 1.0));

    var results = engine.Evaluate(snapshot);
    AssertEqual(true, results.Any(result => result.Reason == "long_continuous_activity"));
    AssertEqual(true, results.Any(result => result.Reason == "same_window_long_time"));
}

static void TestCooldown()
{
    var cooldown = new AdviceCooldown(new AdviceSettings { GlobalCooldownMinutes = 10, SameReasonCooldownMinutes = 30 });
    var now = DateTimeOffset.Now;
    var candidate = new AdviceCandidate("reason", "message", "low");
    AssertEqual(true, cooldown.CanSpeak(candidate, now));
    cooldown.MarkSpoken(candidate, now);
    AssertEqual(false, cooldown.CanSpeak(candidate, now.AddMinutes(1)));
}

static void AssertEqual<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"expected={expected}, actual={actual}");
    }
}
