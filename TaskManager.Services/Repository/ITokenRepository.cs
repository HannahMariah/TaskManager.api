using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Services.Repository
{
    public interface ITokenRepository
    {
        public Task<string> GetToken();

    }
}
