# Potential defect or testing risk: Basket add flow may not provide a clear success signal

## Description

The add-to-basket flow appears to rely on a redirect back to the basket page after the POST completes. In a browser session, the user may not receive an obvious confirmation that the item was added successfully, especially when the basket page renders with the same layout and no explicit success banner or item-count change is visible immediately.

## Steps to reproduce

1. Open the storefront home page.
2. Click an item’s Add to Basket button.
3. Observe the resulting page after the POST completes.
4. Check whether the user receives a clear success indication and whether the added item is immediately visible in the basket view.

## Expected result

After adding an item to the basket, the user should see a clear indication that the item was added successfully, and the basket view should immediately show the newly added product.

## Actual result or observed risk

The current flow redirects to the basket page, but the UI does not appear to provide an explicit success confirmation beyond the basket content changing. In testing, this creates a risk that users may not clearly understand whether the action succeeded, especially in slower or interrupted network conditions.

## Impact

This can lead to user confusion, missed conversions, and unreliable automated UI validation because the success state depends on visual interpretation rather than an explicit confirmation message or state change.

## Severity and priority

- Severity: Medium
- Priority: Medium

## Recommended fix

Add a visible success indicator after the add-to-basket action, such as a confirmation message or a clearly updated basket counter, and ensure the UI preserves that feedback on the redirected page. Automated tests should assert the confirmation state explicitly rather than relying only on the presence of basket content.
