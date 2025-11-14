/*
 *   _   _                _         _   _     ____                  _
 *  | | | |___  ___ _ __ / \  _   _| |_| |__ / ___|  ___ _ ____   _(_) ___ ___
 *  | | | / __|/ _ \ '__/ _ \| | | | __| '_ \\___ \ / _ \ '__\ \ / / |/ __/ _ \
 *  | |_| \__ \  __/ | / ___ \ |_| | |_| | | |___) |  __/ |   \ V /| | (_|  __/
 *   \___/|___/\___|_|/_/   \_\__,_|\__|_| |_|____/ \___|_|    \_/ |_|\___\___|
 *
 * Copyright (C) 2024 pixelwhiz
 *
 * This software is distributed under "GNU General Public License v3.0".
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License v3.0
 * along with this program. If not, see <https://opensource.org/licenses/GPL-3.0>.
 */


using UserAuthService.Application.Common.DTOs;
using UserAuthService.Application.Common.Repository.Interfaces;
using UserAuthService.Application.Services.Interfaces;
using UserAuthService.Domain.Entities;

namespace UserAuthService.Application.Services.Implementation;

public class AuthService : IAuthService
{

    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    
    public async Task<RegisterResponse> Register(RegisterDto registerDto)
    {
        var user = new UserEntity
        {
            Username = registerDto.Username,
            Email = registerDto.Email,
            Password = registerDto.Password,
            Roles = new List<string>() { "User" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // _userRepository.Add(user);
        // await _userRepository.SaveChangesAsync();

        return new RegisterResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }

}