# Platform.Catalog.API

## Public

- [x] `GET /api/catalog/products` - `Platform.MerchantUI/src/features/product/queries/product-queries.ts`
- [x] `GET /api/catalog/products/{productId}` - `Platform.MerchantUI/src/features/product/queries/product-queries.ts`
- [x] `GET /api/catalog/categories` - `Platform.MerchantUI/src/shared/lib/category-queries.ts`
- [x] `GET /api/catalog/stores/{slug}/products` - `Platform.MerchantUI/src/features/seller/queries/seller-queries.ts`
- [x] `GET /api/catalog/product-medias` - `Platform.MerchantUI/src/features/product/queries/product-queries.ts`

## Authenticated

- [x] `GET /api/catalog/manage/products/me/pending` - `Platform.MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `POST /api/catalog/manage/products` - `Platform.MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `PUT /api/catalog/manage/products/{id}` - `Platform.MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `DELETE /api/catalog/manage/products/{id}` - `Platform.MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `POST /api/catalog/manage/products/{id}/approvals/owner` - `Platform.MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `GET /api/catalog/manage/stores/me/products/pending-owner-review` - `Platform.MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `GET /api/catalog/manage/products/{id}/upload-authorization` - `Platform.ProductCoverUpload.Function/Services/CatalogApiClient.cs`, `Platform.ProductMediaUpload.Function/Services/CatalogApiClient.cs`
- [x] `PUT /api/catalog/manage/products/{id}/cover` - `Platform.ProductCoverUpload.Function/Services/CatalogApiClient.cs`
- [x] `PUT /api/catalog/manage/products/{id}/medias` - `Platform.ProductMediaUpload.Function/Services/CatalogApiClient.cs`


## Admin

- [x] `POST /api/catalog/manage/categories` - `Platform.AdminUI/src/features/categories/categoriesService.ts`
- [x] `PUT /api/catalog/manage/categories/{id}` - `Platform.AdminUI/src/features/categories/categoriesService.ts`
- [x] `DELETE /api/catalog/manage/categories/{id}` - `Platform.AdminUI/src/features/categories/categoriesService.ts`
