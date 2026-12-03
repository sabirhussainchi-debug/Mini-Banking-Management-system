using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Mini_Banking_Managemenet_System
{
    internal class AuthController
    {
        private readonly IUserRepository repository;

        public AuthController(IUserRepository repo)
        {
            repository = repo;
        }

        public bool Login(string username, string password, string role)
        {
            return repository.ValidateLogin(username, password, role);

        }

        public DataTable AuthenticateCustomer(string user, string pass)
        {
            // High Cohesion: Only handles authentication and data retrieval
            return repository.GetCustomerLoginDetails(user, pass);
        }
    }

}
