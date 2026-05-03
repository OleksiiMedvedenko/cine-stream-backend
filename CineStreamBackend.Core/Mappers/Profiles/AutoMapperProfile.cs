using AutoMapper;
using Models.DaoModels.Categories.Movie;
using Models.DaoModels.Genre;
using Models.DaoModels.Users;
using Models.DtoModels.Categories.Movie;
using Models.DtoModels.Genre;
using Models.DtoModels.User;

namespace CineStreamBackend.Core.Mappers.Profiles
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<MovieDao, MovieDto>().ReverseMap();
            CreateMap<GenreDao, GenreDto>().ReverseMap();
            CreateMap<MovieGenreDao, MovieGenreDto>().ReverseMap();

            CreateMap<UserDao, UserDto>().ReverseMap();
        }
    }
}
