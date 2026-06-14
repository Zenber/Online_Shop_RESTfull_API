using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Online_Shop_RESTfull_API.DTOs;
using Online_Shop_RESTfull_API.Model;
using Online_Shop_RESTfull_API.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Online_Shop_RESTfull_API.Services
{
    public class AuthService
    {
        private UserRepository _userRepository;
        private JwtService _jwtService;

        public AuthService(UserRepository userRepository, JwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        internal async Task<string> LoginAsync(LoginDTO data)
        {
            var user = await _userRepository.GetByEmail(data.Email);

            if (user == null)
            {
                throw new Exception("User not found.");
            }

            //validace hesla
            var isValidPassword = BCrypt.Net.BCrypt.Verify(data.Password, user.PasswordHash);

            if (!isValidPassword)
            {
                throw new Exception("Wrong password.");
            }

            return _jwtService.GenerateToken(user);
        }

        internal async Task RegisterAsync(RegisterDTO data)
        {
            var userExists = await _userRepository.UserExists(data.Email);


            if (userExists)
            {
                throw new Exception("User with this email already exists.");
            }

            // Хешування пароля
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(data.Password);

            // Створеняя користкуача 
            var user = new User
            {
                UserEmail = data.Email,
                UserName = data.FullName,
                PasswordHash = hashedPassword,
                Role = "Customer"
            };

            // Збереження користувача в базі даних
            await _userRepository.AddUser(user);
        }
    }
}
