using Microsoft.EntityFrameworkCore;
using MyShop.DbModels;
using MyShop.Models;

namespace MyShop.PanelService
{
    public class AdminPanelService
    {
        private readonly MyShopContext _context;       
        
        public AdminPanelService(MyShopContext context)
        {
            _context = context;
        }

        public async Task<ResponseModel> Register(RegistrationModel registrationModel)
        {
         var existingAdmin = await _context.AdminInfos.FirstOrDefaultAsync(x => x.Email == registrationModel.Email);

            if (existingAdmin != null)
            {
                return new ResponseModel
                {
                    Success = false,
                    Message = "Admin with this email already exists."
                };
            }

            var dbAdminInfo =new AdminInfo
            {
                Name = registrationModel.Name,
                Email = registrationModel.Email,
                Password = registrationModel.Password
            };

            await _context.AdminInfos.AddAsync(dbAdminInfo);
            await _context.SaveChangesAsync();

            return new ResponseModel
            {
                Success = true,
                Message = "Admin registered successfully."
            };

        }
    
        public async Task<ResponseModel> Login(LoginModel loginModel)
        {
            var user = await _context.AdminInfos.FirstOrDefaultAsync(x => x.Email == loginModel.EmailId);
            if (user == null)
            {
                return new ResponseModel
                {
                    Success = false,
                    Message = "Email not found."
                };
            }
            if ( user.Password != loginModel.Password)
            {
                return new ResponseModel
                {
                    Success = false,
                    Message = "Incorrect password."
                };
                
            }
            return new ResponseModel
            {
                Success = true,
                Message = Convert.ToString(user.Id) + "|" + user.Name + "|" + user.Email
            };
        }
    }
}
