using Core.Data.Remote.DTO.Pagination;
using Core.Domain.Model.Pagination;

namespace Core.Data.Mapper;

public static class PaginationResponseDTOExtension
{
    public static PaginationResponse<Model> ToPaginationResponse<Model, DTO>(
        this PaginationResponseDTO<DTO> dto,
        Func<DTO, Model> selector
    )
    {
        return new PaginationResponse<Model>()
        {
            Data = [.. dto.Data.Select(selector)],
            FirstLink = dto.Links.First,
            LastLink = dto.Links.Last,
            CurrentPage = dto.Meta.CurrentPage,
            From = dto.Meta.From,
            LastPage = dto.Meta.LastPage,
            Path = dto.Meta.Path,
            PerPage = dto.Meta.PerPage,
            To = dto.Meta.To,
            Total = dto.Meta.Total,
            NextLink = dto.Links.Next,
            PrevLink = dto.Links.Prev,
        };
    }
}

public static class SearchPaginationResponseDTOExtension
{
    public static SearchPaginationResponse<Model> ToSearchPaginationResponse<Model, DTO>(
        this SearchPaginationResponseDTO<DTO> dto,
        Func<DTO, Model> selector
    )
    {
        return new SearchPaginationResponse<Model>
        {
            Data = [.. dto.Data.Select(selector)],
            LastPage = dto.LastPage
        };
    }
}
