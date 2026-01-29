using ConsoleAppMachineTest.Model;
using ConsoleAppMachineTest.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public Task<User> LoginAsync(string username, string password)
        {
            return _authRepository.LoginAsync(username, password);
        }
    }
}
