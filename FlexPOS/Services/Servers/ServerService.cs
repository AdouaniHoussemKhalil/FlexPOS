using FlexPOS.Services.Servers.Models;
using FlexPOS.Core.Entites;
using FlexPOS.Data.Repos.Interfaces;

namespace FlexPOS.Services.Servers
{
    public class ServerService : IServerService
    {
        private readonly IRepo<Server> _serverRepo;
        public ServerService(IRepo<Server> serverRepo)
        {
            _serverRepo = serverRepo ?? throw new ArgumentNullException(nameof(serverRepo));
        }

        public Server Create(CreateServer createServer)
        {
            ArgumentNullException.ThrowIfNull(createServer);
            var server = new Server(createServer.TenantId, createServer.Name);
            _serverRepo.Add(server);
            return server;
        }

        public void Delete(Guid id)
        {
            var server = GetById(id);
            _serverRepo.Delete(server);
        }

        public IEnumerable<Server> Filter(Func<Server, bool> predicate)
        {
            return _serverRepo.Filter(predicate);
        }

        public IEnumerable<Server> GetAll()
        {
            return _serverRepo.GetAll();
        }

        public Server GetById(Guid id)
        {
            return _serverRepo.GetFirstOrDefault(x => x.Id == id) ??
                   throw new ArgumentException("Server not found", nameof(id));
        }

        public Server Update(UpdateServer updateServer)
        {
            ArgumentNullException.ThrowIfNull(updateServer);
            var server = GetById(updateServer.ServerId);
            server.Name = updateServer.Name ?? server.Name;
            _serverRepo.Update(server);
            return server;
        }
    }
}