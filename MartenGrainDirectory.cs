using Marten;
using Npgsql;

namespace WebNet.OrleansToolkit.MartenGrainDirectory
{
    public class MartenGrainDirectory(StoreOptions options) : Orleans.GrainDirectory.IGrainDirectory, IAsyncDisposable
    {
        private readonly DocumentStore store = DocumentStore.For(o => o = options);


        public async ValueTask DisposeAsync()
        {
            GC.SuppressFinalize(this);
            await this.store.DisposeAsync();
        }

        public async Task<GrainAddress> Lookup(GrainId grainId)
        {
            await using IDocumentSession session = this.store.LightweightSession();

            if (await session.CheckExistsAsync<DirectoryEntry>(grainId.ToString()))
            {
                var result = await session.LoadAsync<DirectoryEntry>(grainId.ToString());
                return DirectoryEntry.GetGrainAddress(result);
            }
            else
            {
                return null;
            }
        }

        public async Task<GrainAddress> Register(GrainAddress address)
        {
            await using IDocumentSession session = this.store.LightweightSession();

            session.Store<DirectoryEntry>(DirectoryEntry.Create(address));
            await session.SaveChangesAsync();

            return address;
        }

        public async Task Unregister(GrainAddress address)
        {
            await using IDocumentSession session = this.store.LightweightSession();

            if (await session.CheckExistsAsync<DirectoryEntry>(address.GrainId.ToString()))
            {
                var entry = DirectoryEntry.Create(address);
                session.Delete<DirectoryEntry>(entry);
                await session.SaveChangesAsync();
            }
        }

        public Task UnregisterSilos(List<SiloAddress> siloAddresses)
        {
            throw new NotSupportedException();
        }
    }
}
