using Core.Data.Local.Database;
using Core.Data.Local.Entity;
using Core.Data.Mapper;
using Core.Data.Remote.DTO;
using Core.Data.Remote.DTO.Pagination;
using Core.Domain.Model;
using Core.Domain.Model.Pagination;
using Core.Util.Api;
using Microsoft.EntityFrameworkCore;
using ProductFeature.Domain.Repository;
using System.Reactive.Disposables;
using System.Reactive.Linq;

namespace ProductFeature.Data.Repository;

public class ProductRepositoryImpl(
    ApiService apiService,
    PocketGoodsDatabaseContext database
) : IProductRepository
{
    public IObservable<Resource<Product?>> GetProduct(long id)
    {
        return Observable.Create<Resource<Product?>>(observer =>
        {
            var cancellationToken = new CancellationTokenSource();

            _ = Task.Run(async () =>
            {
                try
                {
                    ProductEntity? productEntity = await database
                        .ProductEntities
                        .Where(product => product.Id == id)
                        .Include(product => product.Media)
                        .FirstOrDefaultAsync();

                    observer.OnNext(
                        new Resource<Product?>.Loading(data: productEntity?.ToProduct())
                    );
                }
                catch
                {
                    observer.OnNext(
                        new Resource<Product?>.Loading(data: null)
                    );
                }

                using var transaction = database.Database.BeginTransaction();

                try
                {
                    ProductDTO productDTO = await apiService.Get<ProductDTO>(
                        url: $"product/details/{id}"
                    );

                    ProductEntity productEntity = productDTO.ToProductEntity();

                    ProductEntity? existingEntity = await database.ProductEntities
                        .Include(p => p.Media)
                        .FirstOrDefaultAsync(p => p.Id == productEntity.Id);

                    if (existingEntity != null)
                    {
                        database
                            .ImageEntities
                            .RemoveRange(existingEntity.Media);

                        database
                            .ProductEntities
                            .Remove(existingEntity);
                    }

                    database.ProductEntities.Add(productEntity);
                    foreach (ImageDTO imageDTO in productDTO.Media)
                    {
                        await database.ImageEntities.AddAsync(
                            imageDTO.ToImageEntity(
                                productId: productDTO.Id
                            )
                        );
                    }

                    await database.SaveChangesAsync();
                    await transaction.CommitAsync();

                    observer.OnNext(
                        new Resource<Product?>.Success(data: productEntity.ToProduct())
                    );

                    observer.OnCompleted();
                }
                catch (DbUpdateException exp)
                {
                    await transaction.RollbackAsync();

                    throw new ApiException(
                        "An error occurred while updating product detail",
                        exp
                    );
                }
                catch (Exception exp)
                {
                    await transaction.RollbackAsync();

                    observer.OnNext(
                        new Resource<Product?>.Error(data: null, exception: exp)
                    );

                    observer.OnCompleted();
                }
            }, cancellationToken.Token);

            return Disposable.Create(() =>
            {
                cancellationToken.Cancel();
            });
        });
    }

    public IObservable<Resource<PaginationResponse<ProductPreview>>> GetProducts(int page)
    {
        return Observable.Create<Resource<PaginationResponse<ProductPreview>>>(observer =>
        {
            var cancellationToken = new CancellationTokenSource();

            _ = Task.Run(async () =>
            {
                observer.OnNext(
                    new Resource<PaginationResponse<ProductPreview>>.Loading(
                        data: PaginationResponse<ProductPreview>.Empty
                        )
                    );

                try
                {
                    PaginationResponseDTO<ProductPreviewDTO> response = await apiService
                        .RawGet<PaginationResponseDTO<ProductPreviewDTO>>($"products?page={page}");

                    var data = response.ToPaginationResponse(dto => dto.ToProductPreview());

                    observer.OnNext(
                            new Resource<PaginationResponse<ProductPreview>>.Success(data)
                    );

                    observer.OnCompleted();
                }
                catch (Exception e)
                {
                    observer.OnNext(
                            new Resource<PaginationResponse<ProductPreview>>.Error(
                                data: PaginationResponse<ProductPreview>.Empty,
                                exception: e
                            )
                    );

                    observer.OnCompleted();
                }

            }, cancellationToken.Token);

            return Disposable.Create(() => cancellationToken.Cancel());
        });
    }

    public IObservable<Resource<List<ProductPreview>>> GetSuggestedProducts(string query)
    {
        return Observable.Create<Resource<List<ProductPreview>>>(observer =>
        {
            var cancellationTokenSource = new CancellationTokenSource();

            _ = Task.Run(async () =>
                {
                    observer.OnNext(new Resource<List<ProductPreview>>.Loading(data: []));

                    try
                    {
                        List<ProductPreviewDTO> response = await apiService
                            .Post<List<ProductPreviewDTO>>(
                            url: "product/search-suggestions",
                            data: new { search_query = query }
                        );

                        observer.OnNext(
                            new Resource<List<ProductPreview>>.Success(
                                data: [.. response.Select((dto) => dto.ToProductPreview())]
                            )
                        );

                        observer.OnCompleted();

                    }
                    catch (Exception exp)
                    {
                        observer.OnNext(
                            new Resource<List<ProductPreview>>.Error(
                                data: [],
                                exception: exp
                            )
                        );
                        observer.OnCompleted();
                    }
                },
                cancellationTokenSource.Token
            );

            return Disposable.Create(() =>
            {
                cancellationTokenSource.Cancel();
            });
        });
    }

    public IObservable<Resource<PaginationResponse<ProductPreview>>> SearchProducts(
        string query,
        int page
    )
    {
        return Observable.Create<Resource<PaginationResponse<ProductPreview>>>(observer =>
        {
            var cancelationTokenSource = new CancellationTokenSource();

            _ = Task.Run(
                async () =>
                {
                    observer.OnNext(
                        new Resource<PaginationResponse<ProductPreview>>.Loading(
                            data: PaginationResponse<ProductPreview>.Empty
                        )
                    );

                    try
                    {
                        PaginationResponseDTO<ProductPreviewDTO> response =
                            await apiService.RawPost<PaginationResponseDTO<ProductPreviewDTO>>(
                                url: $"product/search?page={page}",
                                data: new { search_query = query }
                            );

                        var data = response.ToPaginationResponse(dto => dto.ToProductPreview());

                        observer.OnNext(
                            new Resource<PaginationResponse<ProductPreview>>.Success(data)
                        );

                        observer.OnCompleted();
                    }
                    catch (Exception e)
                    {
                        observer.OnNext(
                            new Resource<PaginationResponse<ProductPreview>>.Error(
                                data: PaginationResponse<ProductPreview>.Empty,
                                exception: e
                            )
                        );

                        observer.OnCompleted();
                    }
                },
                cancelationTokenSource.Token
            );

            return Disposable.Create(() =>
            {
                cancelationTokenSource.Cancel();
            });
        });
    }
}
