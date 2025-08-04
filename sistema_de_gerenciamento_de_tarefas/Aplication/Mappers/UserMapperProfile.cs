using AutoMapper;
using sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.User;
using sistema_de_gerenciamento_de_tarefas.Domain.Entities;

namespace sistema_de_gerenciamento_de_tarefas.Aplication.Mappers
{
    public class UserMapperProfile : Profile
    {
        public UserMapperProfile()
        {
            CreateMap<User, UserDto>();
        }
    }
}
