# Catalog.API

## Public

- [x] `GET /api/catalog/products` - `MerchantUI/src/features/product/queries/product-queries.ts`
- [x] `GET /api/catalog/products/{productId}` - `MerchantUI/src/features/product/queries/product-queries.ts`
- [x] `GET /api/catalog/categories` - `MerchantUI/src/shared/lib/category-queries.ts`
- [x] `GET /api/catalog/stores/{slug}/products` - `MerchantUI/src/features/seller/queries/seller-queries.ts`
- [x] `GET /api/catalog/product-medias` - `MerchantUI/src/features/product/queries/product-queries.ts`

## Authenticated

- [x] `GET /api/catalog/manage/products/me/pending` - `MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `POST /api/catalog/manage/products` - `MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `PUT /api/catalog/manage/products/{id}` - `MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `DELETE /api/catalog/manage/products/{id}` - `MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `POST /api/catalog/manage/products/{id}/approvals/owner` - `MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `GET /api/catalog/manage/stores/me/products/pending-owner-review` - `MerchantUI/src/features/store/queries/store-product-manage-queries.ts`
- [x] `GET /api/catalog/manage/products/{id}/upload-authorization` - `ProductCoverUpload.Function/Services/CatalogApiClient.cs`, `ProductMediaUpload.Function/Services/CatalogApiClient.cs`
- [x] `PUT /api/catalog/manage/products/{id}/cover` - `ProductCoverUpload.Function/Services/CatalogApiClient.cs`
- [x] `PUT /api/catalog/manage/products/{id}/medias` - `ProductMediaUpload.Function/Services/CatalogApiClient.cs`


## Admin

- [x] `POST /api/catalog/manage/categories` - `AdminUI/src/features/categories/categoriesService.ts`
- [x] `PUT /api/catalog/manage/categories/{id}` - `AdminUI/src/features/categories/categoriesService.ts`
- [x] `DELETE /api/catalog/manage/categories/{id}` - `AdminUI/src/features/categories/categoriesService.ts`
