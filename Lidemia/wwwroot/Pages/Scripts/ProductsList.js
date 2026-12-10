var ProductsList = ProductsList || (function () {

    return {

        init: function (data) {
            ProductsList.urls = data.urls;
            this.bindEvents();
        },

        bindEvents: function () {
            //document.querySelector("#searchBtn").addEventListener("click", ProductsList.search);

            const searchControls = document.querySelectorAll('.search-filter');

            searchControls.forEach((elem) => {
                elem.addEventListener("change", ProductsList.handleFilterControls);
            })

        },

        addToCart: function (id) {

        },

        showPreview: function (id) {

        },

        search: function () {

            var uri = URI(ProductsList.urls.baseUrl);

            var priceFrom = document.querySelector("#priceFrom").value;
            var priceTo = document.querySelector("#priceTo").value;

            var isInStock = document.querySelector("#productAvailabilityFilterInStock");
            var isPreOrder = document.querySelector("#productAvailabilityFilterPreOrder");
            var isOutOfStock = document.querySelector("#productAvailabilityFilterOutOfStock");

            if (isInStock.checked || isPreOrder.checked || isOutOfStock.checked) {
                var types = [];

                if (isInStock.checked) {
                    types.push(isInStock.value);
                }

                if (isPreOrder.checked) {
                    types.push(isPreOrder.value);
                }

                if (isOutOfStock.checked) {
                    types.push(isOutOfStock.value);
                }

                uri.addSearch("availability", types);

            }

            if (priceFrom) {
                uri.addSearch({ priceFrom: priceFrom });
            }

            if (priceTo) {
                uri.addSearch({ priceTo: priceTo });
            }

            window.location = uri.toString();
        },

        handleFilterControls: function (sender) {
            if (ProductsList.filterTimeout) {
                clearTimeout(ProductsList.filterTimeout);
            }

            ProductsList.filterTimeout = setTimeout(ProductsList.search, 600);
        }

    }

})();