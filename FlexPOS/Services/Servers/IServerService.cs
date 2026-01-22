using FlexPOS.Core.Entites;
using FlexPOS.Services.Servers.Models;

namespace FlexPOS.Services.Servers
{
    public interface IServerService
    {
        Server Create(CreateServer createServer);
        Server GetById(Guid id);
        IEnumerable<Server> GetAll();
        IEnumerable<Server> Filter(Func<Server, bool> predicate);
        Server Update(UpdateServer updateServer);
        void Delete(Guid id);
    }
}

