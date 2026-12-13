using Marten.Schema;

namespace WebNet.OrleansToolkit.MartenGrainDirectory
{
    [MartenDocument]
    public sealed record DirectoryEntry
    {
        [JasperFx.Identity] public string GrainId { get; set; }
        public string ActivationId { get; set; }
        public string SiloAddress { get; set; }
        public long MembershipVersion { get; set; }

        public static DirectoryEntry Create(Orleans.Runtime.GrainAddress address)
        {
            return new()
            {
                GrainId = address.GrainId.ToString(),
                ActivationId = address.ActivationId.ToParsableString(),
                MembershipVersion = address.MembershipVersion.Value,
                SiloAddress = address.SiloAddress.ToParsableString()
            };
        }

        public static GrainAddress GetGrainAddress(DirectoryEntry entry)
        {
            return new()
            {
                ActivationId = Orleans.Runtime.ActivationId.FromParsableString(entry.ActivationId),
                GrainId = Orleans.Runtime.GrainId.Parse(entry.GrainId),
                MembershipVersion = new(entry.MembershipVersion),
                SiloAddress = Orleans.Runtime.SiloAddress.FromParsableString(entry.SiloAddress)
            };
        }
    }
}
