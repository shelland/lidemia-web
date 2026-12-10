var SupplierProducts = SupplierProducts || (function () {

    return {

        init: function (data) {
            SupplierProducts.urls = data.urls;
            SupplierProducts.values = data.values;

            this.bindEvents();
        },

        bindEvents: function () {
            document.querySelector("#visibilityCheck").addEventListener("change", function (elem) {
                const isVisible = elem.target.checked;
                SupplierProducts.saveVisibility(elem.target.dataset.id, isVisible);
            });
        },

        saveVisibility: async function (id, state) {

            var payload = {
                productId: id,
                isVisible: state
            };

            const response = await window.appFetch(SupplierProducts.urls.setVisibilityStateUrl, {
                method: "POST",
                body: JSON.stringify(payload)
            });

            if (!response.isOk) {

            }

            const result = await response.json();

            if (!result.isSuccess) {
                var errors = result.data.errors;
                var messages = "";

                for (var error of errors) {
                    messages += Shared.getResourceMessage(error) + "\n";
                }

                document.querySelector("#visibilityCheck").checked = !state;
                document.querySelector("#visibilityWarning").classList.remove("d-none");
                document.querySelector("#errorMessages").innerHTML = messages;
            }
            else {
                document.querySelector("#visibilityWarning").classList.add("d-none");
            }
        },

        setVisibility: function (id, state) {

            var check = document.querySelector("#visibilityCheck");
            check.checked = !state;
            check.dataset.id = id;

            const modalElement = document.querySelector("#setVisibilityModal");

            const setStateModal = new bootstrap.Modal(modalElement, {
                focus: true
            });

            document.querySelector("#visibilityWarning").classList.add("d-none");

            setStateModal.show();
        }

    }

})();