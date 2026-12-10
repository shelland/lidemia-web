var WishList = WishList || (function () {

    return {

        init: function (data) {
            WishList.urls = data.urls;
            this.bindEvents();
        },

        bindEvents: function () {
            document.querySelectorAll("a.item-like").forEach((elem) => {
                elem.addEventListener("click", (e, a) => {
                    WishList.removeItem(e.currentTarget);
                });
            })
        },

        removeItem: async function (sender) {
            const productId = sender.dataset.productId;

            var payload = {
                productId: productId
            };

            const response = await window.appFetch(WishList.urls.removeFromListUrl, {
                method: "POST",
                body: JSON.stringify(payload)
            });

            if (!response.ok) {

            }
        }

    }

})();