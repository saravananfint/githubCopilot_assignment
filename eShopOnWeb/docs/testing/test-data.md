# Test data reference

This document summarizes representative test data for the core domain entities in this repository. The examples follow the existing model shape used by the application and the current unit test builders.

## Products

### Positive scenarios

| Scenario | CatalogTypeId | CatalogBrandId | Name | Description | Price | PictureUri |
| --- | ---: | ---: | --- | --- | ---: | --- |
| Valid catalog item | 1 | 2 | .NET Bot Black Sweatshirt | A seeded product used by the storefront | 19.49 | images\\products\\1.png |
| Valid catalog item with custom details | 3 | 4 | Roslyn Red Sheet | A catalog item with a clear description | 12.99 | images\\products\\2.png |

### Negative scenarios

| Scenario | CatalogTypeId | CatalogBrandId | Name | Description | Price | PictureUri | Expected outcome |
| --- | ---: | ---: | --- | --- | ---: | --- | --- |
| Missing name | 1 | 2 | "" | Valid description | 10.00 | images\\products\\3.png | Reject because name is required |
| Missing description | 1 | 2 | Valid name | "" | 10.00 | images\\products\\4.png | Reject because description is required |
| Non-positive price | 1 | 2 | Valid name | Valid description | 0 | images\\products\\5.png | Reject because price must be greater than zero |

## Basket

### Positive scenarios

| Scenario | BuyerId | CatalogItemId | UnitPrice | Quantity |
| --- | --- | ---: | ---: | ---: |
| New basket with single item | buyer-001 | 100 | 19.49 | 1 |
| Basket with existing item quantity increment | buyer-001 | 100 | 19.49 | 2 |
| Basket with multiple unique items | buyer-002 | 101 | 12.99 | 1 |

### Negative scenarios

| Scenario | BuyerId | CatalogItemId | UnitPrice | Quantity | Expected outcome |
| --- | --- | ---: | ---: | ---: | --- |
| Negative quantity | buyer-003 | 102 | 8.00 | -1 | Reject because quantity cannot be negative |
| Zero quantity for empty-item removal | buyer-003 | 103 | 5.00 | 0 | Item is removed by `RemoveEmptyItems()` |

## Orders

### Positive scenarios

| Scenario | BuyerId | Item count | UnitPrice | Units | Expected total |
| --- | --- | ---: | ---: | ---: | ---: |
| Single order item | buyer-001 | 1 | 10.00 | 2 | 20.00 |
| Multiple order items | buyer-001 | 2 | 5.00 / 3.50 | 2 / 1 | 13.50 |

### Negative scenarios

| Scenario | BuyerId | Item count | UnitPrice | Units | Expected outcome |
| --- | --- | ---: | ---: | ---: | --- |
| Empty order | buyer-002 | 0 | — | — | Total should be 0 |
| Missing buyer id | "" | 1 | 10.00 | 1 | Reject because buyer id is required |
