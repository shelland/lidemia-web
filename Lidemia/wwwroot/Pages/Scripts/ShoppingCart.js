var ShoppingCart = ShoppingCart || (function () {

    return {

        init: function (data) {
            ShoppingCart.values = data.values;
            ShoppingCart.urls = data.urls;

            this.bindEvents();
        },

        bindEvents: function () {
            document.querySelectorAll("input.item-quantity").forEach(el => {
                el.addEventListener("change", function (evt) {
                    const quantity = this.value;
                    const productId = this.dataset.product;

                    ShoppingCart.updateQuantity(productId, quantity);
                })
            });

            const modalElement = document.querySelector("#outOfStockModal");
            const outOfStockModal = new bootstrap.Modal(modalElement, {
                focus: true
            });

            document.querySelectorAll(".out-of-stock-warn").forEach(el => {
                el.addEventListener("click", function () {
                    outOfStockModal.show();
                })
            });
        },

        addToCart: function () {

        },

        updateQuantity: async function (productId, quantity) {
            // console.log(`${productId}; ${quantity}`);

            if (ShoppingCart.values.timeout) {
                clearTimeout(ShoppingCart.values.timeout);
            }

            ShoppingCart.values.timeout = setTimeout(async function () {

                const response = await window.appFetch(ShoppingCart.urls.addToCartUrl, {
                    method: "POST",
                    body: JSON.stringify({
                        productId: productId,
                        qty: quantity
                    })
                });

                if (!response.ok) {

                }

                const json = await response.json();
            }, 1000);


        }

    }

})();