using AutoMapper;
using MCAPI.Application.DTOs;
using MCAPI.Application.IRepository;
using MCAPI.Application.IServices;
using MCAPI.Core.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCAPI.Application.Services
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IRefreshTokenRepository _refreshRepository;
        private readonly IMapper _mapper;
        public RefreshTokenService(IRefreshTokenRepository refreshRepository, IMapper mapper)
        {
            _mapper = mapper;
            _refreshRepository = refreshRepository;

        }
        public async Task<RefreshToken> Add(RefreshToken refreshDto)
        {
            try
            {
                RefreshToken createdTokenDTO = null;
                var refresh = _mapper.Map<RefreshToken>(refreshDto);

                //if (await _userRepository.ExistAsync(user))
                //{
                //    return createdUserDTO;
                //}
                var createdRefreshToken = await _refreshRepository.Add(refresh);

                createdTokenDTO = await Get(refresh.Token);
                return createdTokenDTO;
            }

            catch { throw; }

        }


        public async Task<RefreshToken> Get(string token)
        {
           /* var token =*/ return await _refreshRepository.Get(token);
            //return _mapper.Map<RefreshToken>(token);
        }


        public async Task Update(RefreshToken token)
        {
             await _refreshRepository.Update(token);
        }

        public async Task RevokeByUserId(Guid UserId)
        {
            await _refreshRepository.RevokeByUserId(UserId);
        }


    }
}
