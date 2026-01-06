using safonchik40331Labs.Domain.Entites;
using safonchik40331Labs.Domain.Models;

namespace safonchik40331Labs.UI.Services
{
    public interface IAuthorService
    {
        /// <summary>
        /// Получение списка всех авторов
        /// </summary>
        public Task<ResponseData<List<Author>>> GetAuthorListAsync();
    }
}
