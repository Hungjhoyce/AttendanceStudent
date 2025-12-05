using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AttendanceStudent.DTOs.Account_DTOs;
using AttendanceStudent.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AttendanceStudent.Repositories
{
    public class UserRepository
    {
        private readonly UserManager<IdentityUser<Guid>> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly SignInManager<IdentityUser<Guid>> _signInManager;

        public UserRepository(
            UserManager<IdentityUser<Guid>> userManager,
            SignInManager<IdentityUser<Guid>> signInManager,
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IdentityResult> CreateUser(IdentityUser<Guid> user, string password)
        {
            return await _userManager.CreateAsync(user, password);
        }

        public async Task<IdentityResult> AddRole(IdentityUser<Guid> user, string role)
        {
            return await _userManager.AddToRoleAsync(user, role);
        }

        public async Task<IdentityUser<Guid>?> GetUserByName(string username)
        {
            return await _userManager.FindByNameAsync(username);
        }

        public async Task<IdentityUser<Guid>?> GetUserById(Guid id)
        {
            // FindByIdAsync nhận string, nên ToString()
            return await _userManager.FindByIdAsync(id.ToString());
        }

        public async Task<bool> CheckPassword(IdentityUser<Guid> user, string password)
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }

        public async Task<IdentityResult> ChangePassword(IdentityUser<Guid> user, string oldPassword, string newPassword)
        {
            return await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);
        }

        public async Task<SignInResult> UserSignIn(IdentityUser<Guid> user, LoginDTO loginDto)
        {
            return await _signInManager.CheckPasswordSignInAsync(
                user,
                loginDto.Password,
                lockoutOnFailure: false
            );
        }

        public async Task Logout()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<IdentityResult> UpdateUser(IdentityUser<Guid> user)
        {
            return await _userManager.UpdateAsync(user);
        }

        public async Task<IList<string>> GetRoles(IdentityUser<Guid> user)
        {
            return await _userManager.GetRolesAsync(user);
        }

        public async Task<IList<IdentityUser<Guid>>> GetUsersWithRole(string role)
        {
            return await _userManager.GetUsersInRoleAsync(role);
        }

        public async Task<bool> checkUserRole(IdentityUser<Guid> user, string role)
        {
            return await _userManager.IsInRoleAsync(user, role);
        }

        public async Task<IdentityResult> RemoveUser(IdentityUser<Guid> user)
        {
            return await _userManager.DeleteAsync(user);
        }

        public async Task<IdentityResult> RemoveUserFromRole(IdentityUser<Guid> user, string role)
        {
            return await _userManager.RemoveFromRoleAsync(user, role);
        }

        public async Task<List<IdentityUser<Guid>>> GetUsers()
        {
            return await _userManager.Users.ToListAsync();
        }
    }
}
