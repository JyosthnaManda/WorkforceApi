namespace Workforce.Labs.Week03.ModernCSharp
{
    public class StaffMember
    {
        public required int Id { get; init;}
        public required string Name { get; init;}
        public string? Location { get; init;}
        public StaffMember? Manager { get; init;}
        public List<string>? Skills { get; set;}
    }
    public static class InitRequiredNullableDemo
    {
        public static void Run()
        {
            var lead = new StaffMember { Id = 1, Name = "Jyosthna", Location = "Bangalore" };
            var asha = new StaffMember { Id = 101, Name = "Asha", Manager = lead };
            var ravi = new StaffMember { Id = 102, Name = "Ravi" };

            // Step A: uncomment ONE at a time, read the message, comment it back
            //var bad = new StaffMember { Id = 103 };       // error? Required member 'StaffMember.Name' must be set in the object initializer or attribute constructor.
            // asha.Id = 999;                                // error? Init property or indexer 'StaffMember.Id' can only be assinged while initialisation.
            // string ravisCity = ravi.Location;             // warning? Location may be null here
            // Console.WriteLine(ravi.Location.Length);      // warning? location may be null here

            foreach(var s in new[] { asha, ravi})
            {
                string managerName = s.Manager?.Name ?? "NoManager";
                string city = s.Location ?? s.Manager?.Location ?? "Unknown";
                Console.WriteLine($"{s.Name}: manager {managerName}, city: {city}");  // Predict (Asha, Ravi): Asha: manager lead, city: Unknown Ravi: manager : NoManager , city: Unknown
             
            }

            ravi.Skills ??= new List<string>();
            ravi.Skills.Add("C#");
            ravi.Skills ??= new List<string> { "Ignored" };
            Console.WriteLine($"Ravi Skills :{string.Join(",", ravi.Skills)}"); // Predict: Ravi Skills : C#
        }
    }
}
