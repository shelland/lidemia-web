var CreateProduct = CreateProduct || (function () {

    return {

        init: function (data) {
            CreateProduct.urls = data.urls;
            CreateProduct.values = data.values;
            CreateProduct.values.photos = (data.values.photos || []).map(function (photo) {
                return { photo: photo, file: null, uploaded: true };
            });
            CreateProduct.values.removedPhotoIds = [];
            CreateProduct.values.primaryPhotoId = CreateProduct.normalizeId(data.values.primaryPhotoId);
            CreateProduct.values.previewUrls = [];
            CreateProduct.values.labels = data.labels || {};

            this.bindEvents();
            this.initPlugins();
            this.renderImagesPreview();
            this.initCategories();
            this.addSpecRow();

            if (CreateProduct.values.product) {
                this.loadProduct();
            }
        },

        initDelivery: function () {
            var product = CreateProduct.values.product;
            var options = product && product.deliveryTypes && product.deliveryTypes.supplierDelivery
                ? product.deliveryTypes.supplierDelivery.options
                : null;

            if (!options) {
                return;
            }

            options.forEach(function (option) {
                CreateProduct.addDeliveryRow({
                    deliveryType: option.deliveryType,
                    countryId: CreateProduct.getCountryIdByRegion(option.regionId),
                    regionId: option.regionId,
                    cityId: option.cityId,
                    price: option.price,
                    comment: option.comment
                });
            });
        },

        getCountryIdByRegion: function (regionId) {
            if (!regionId) {
                return null;
            }

            var region = CreateProduct.values.regions.filter(function (item) {
                return String(item.id) === String(regionId);
            })[0];

            return region ? region.countryId : null;
        },

        bindEvents: function () {
            document.getElementById("saveBtn").addEventListener("click", function () {
                CreateProduct.save();
            });

            document.getElementById("images").addEventListener("change", function () {
                CreateProduct.addImages(this.files);
                this.value = "";
            });

            document.getElementById("hasDiscount").addEventListener("change", function () {
                CreateProduct.toggleDiscountSection(this.checked);
            });

            document.querySelector("#addSpecRowBtn").addEventListener("click", function () {
                CreateProduct.addSpecRow();
            });

            document.querySelector("#addDeliveryRowBtn").addEventListener("click", function () {
                CreateProduct.addDeliveryRow();
            });

            document.querySelector("#deliverySelfPickup").addEventListener("change", function (evt) {
                if (evt.target.checked) {
                    document.querySelector("#selfPickupDeliveryOptions").classList.remove("d-none");
                }
                else {
                    document.querySelector("#selfPickupDeliveryOptions").classList.add("d-none");
                }
            });

            document.querySelector("#deliverySupplier").addEventListener("change", function (evt) {
                if (evt.target.checked) {
                    document.querySelector("#supplierDeliveryOptions").classList.remove("d-none");
                }
                else {
                    document.querySelector("#supplierDeliveryOptions").classList.add("d-none");
                }
            });
        },

        toggleDiscountSection: function (isVisible) {
            var section = document.getElementById("discountSection");

            if (!section) {
                return;
            }

            section.classList.toggle("d-none", !isVisible);
        },

        loadProduct: function () {
            var product = CreateProduct.values.product;
            CreateProduct.values.categoryId = CreateProduct.values.product.category.id;

            CreateProduct.values.tagify.addTags(product.tags);

            this.loadDiscount(product);
            this.initDelivery();
        },

        loadDiscount: function (product) {
            var hasDiscount = !!product.hasCurrentDiscount;

            document.getElementById("hasDiscount").checked = hasDiscount;
            document.getElementById("discountPrice").value = product.discountPrice != null ? product.discountPrice : "";
            document.getElementById("discountStartDate").value = CreateProduct.toDateTimeLocalValue(product.discountStartDate);
            document.getElementById("discountEndDate").value = CreateProduct.toDateTimeLocalValue(product.discountEndDate);

            this.toggleDiscountSection(hasDiscount);
        },

        toDateTimeLocalValue: function (value) {
            if (!value) {
                return "";
            }

            var date = new Date(value);

            if (isNaN(date.getTime())) {
                return "";
            }

            var pad = function (number) {
                return String(number).padStart(2, "0");
            };

            return date.getFullYear() +
                "-" + pad(date.getMonth() + 1) +
                "-" + pad(date.getDate()) +
                "T" + pad(date.getHours()) +
                ":" + pad(date.getMinutes());
        },

        initPlugins: function () {
            var regExp = Shared.getHashTagRegExp();

            var tagify = new Tagify(document.getElementById("tags"), {
                pattern: regExp
            });

            CreateProduct.values.tagify = tagify;

            this.initEditor();
        },

        initEditor: function () {
            Wysi({
                el: '#descriptionEditor'
            });
        },

        addImages: function (files) {
            if (!files || !files.length) {
                return;
            }

            Array.prototype.forEach.call(files, function (file) {
                if (file.type.indexOf("image/") !== 0) {
                    return;
                }

                CreateProduct.values.photos.push({ photo: null, file: file, uploaded: false });
            });

            this.renderImagesPreview();
        },

        removeImage: function (item) {
            var index = CreateProduct.values.photos.indexOf(item);

            if (index === -1) {
                return;
            }

            this.closeImagePreview();
            CreateProduct.values.photos.splice(index, 1);

            if (this.isSavedPhoto(item)) {
                CreateProduct.values.removedPhotoIds.push(item.photo.id);

                if (this.isPrimaryPhoto(item)) {
                    CreateProduct.values.primaryPhotoId = null;
                }
            }

            this.renderImagesPreview();
        },

        setPrimaryPhoto: function (item) {
            if (!CreateProduct.isSavedPhoto(item)) {
                return;
            }

            CreateProduct.values.primaryPhotoId = CreateProduct.normalizeId(item.photo.id);
            this.renderImagesPreview();
        },

        isSavedPhoto: function (item) {
            return !!item.photo && !item.file && item.photo.id != null;
        },

        isPrimaryPhoto: function (item) {
            var photoId = CreateProduct.isSavedPhoto(item) ? CreateProduct.normalizeId(item.photo.id) : null;

            return photoId !== null && photoId === CreateProduct.values.primaryPhotoId;
        },

        canRemoveImage: function (item) {
            return this.isSavedPhoto(item) || (!!item.file && !item.uploaded);
        },

        normalizeId: function (id) {
            if (id === null || id === undefined || id === "" || id === 0 || id === "0") {
                return null;
            }

            return String(id);
        },

        markImagesUploaded: function () {
            CreateProduct.values.photos.forEach(function (item) {
                if (item.file) {
                    item.uploaded = true;
                }
            });

            this.renderImagesPreview();
        },

        getPendingImages: function () {
            return CreateProduct.values.photos
                .filter(function (item) { return item.file && !item.uploaded; })
                .map(function (item) { return item.file; });
        },

        getPhotoUrl: function (photo) {
            if (!photo) {
                return "";
            }

            return photo.mediumThumbPath || photo.smallThumbPath || photo.largeThumbPath || photo.originalFilePath || "";
        },

        getPhotoName: function (photo) {
            var path = (photo && photo.originalFilePath) || "";

            return path.substring(path.lastIndexOf("/") + 1);
        },

        createImageColumn: function (options) {
            var labels = CreateProduct.values.labels;

            var column = document.createElement("div");
            column.className = "col-6 col-sm-4 col-md-3";

            var wrapper = document.createElement("div");
            wrapper.className = "position-relative border rounded overflow-hidden" +
                (options.isPrimary ? " border-success border-2" : "");

            var previewBtn = document.createElement("button");
            previewBtn.type = "button";
            previewBtn.className = "btn p-0 border-0 w-100 d-block";
            previewBtn.title = options.imageTitle || "";
            previewBtn.addEventListener("click", options.onImageClick);

            var image = document.createElement("img");
            image.src = options.url;
            image.alt = options.title || "";
            image.className = "w-100 d-block";
            image.style.height = "120px";
            image.style.objectFit = "cover";

            previewBtn.appendChild(image);
            wrapper.appendChild(previewBtn);

            if (options.isPrimary) {
                var primaryBadge = document.createElement("span");
                primaryBadge.className = "badge bg-success position-absolute bottom-0 start-0 m-1";
                primaryBadge.title = labels.primaryImage || "";
                primaryBadge.innerHTML = '<i class="uil uil-check"></i>';

                wrapper.appendChild(primaryBadge);
            }
            else if (options.canSetPrimary) {
                var setPrimaryBtn = document.createElement("button");
                setPrimaryBtn.type = "button";
                setPrimaryBtn.className = "btn btn-sm btn-light border position-absolute bottom-0 start-0 m-1";
                setPrimaryBtn.title = labels.setPrimaryImage || "";
                setPrimaryBtn.innerHTML = '<i class="uil uil-check"></i>';
                setPrimaryBtn.addEventListener("click", options.onSetPrimary);

                wrapper.appendChild(setPrimaryBtn);
            }

            if (options.canPreview) {
                var viewBtn = document.createElement("button");
                viewBtn.type = "button";
                viewBtn.className = "btn btn-sm btn-light border position-absolute top-0 start-0 m-1";
                viewBtn.title = labels.viewImage || "";
                viewBtn.innerHTML = '<i class="uil uil-eye"></i>';
                viewBtn.addEventListener("click", options.onPreview);

                wrapper.appendChild(viewBtn);
            }

            if (options.onRemove) {
                var removeBtn = document.createElement("button");
                removeBtn.type = "button";
                removeBtn.className = "btn btn-sm btn-danger position-absolute top-0 end-0 m-1";
                removeBtn.title = labels.removeImage || "×";
                removeBtn.innerHTML = "&times;";
                removeBtn.addEventListener("click", options.onRemove);

                wrapper.appendChild(removeBtn);
            }

            column.appendChild(wrapper);

            if (options.caption) {
                var caption = document.createElement("div");
                caption.className = "small text-truncate mt-1";
                caption.title = options.caption;
                caption.textContent = options.caption;

                column.appendChild(caption);
            }

            return column;
        },

        showImagePreview: function (url, title) {
            var modalElement = document.getElementById("imagePreviewModal");

            if (!modalElement || typeof bootstrap === "undefined") {
                window.open(url, "_blank");
                return;
            }

            document.getElementById("imagePreviewModalTitle").textContent = title;
            document.getElementById("imagePreviewModalImg").src = url;

            bootstrap.Modal.getOrCreateInstance(modalElement).show();
        },

        closeImagePreview: function () {
            var modalElement = document.getElementById("imagePreviewModal");

            if (!modalElement || typeof bootstrap === "undefined") {
                return;
            }

            var modal = bootstrap.Modal.getInstance(modalElement);

            if (modal) {
                modal.hide();
            }

            document.getElementById("imagePreviewModalImg").removeAttribute("src");
        },

        renderImagesPreview: function () {
            var container = document.getElementById("imagesPreview");

            if (!container) {
                return;
            }

            CreateProduct.values.previewUrls.forEach(function (url) {
                URL.revokeObjectURL(url);
            });

            CreateProduct.values.previewUrls = [];
            container.innerHTML = "";

            CreateProduct.values.photos.forEach(function (item) {
                var isLocal = !!item.file;
                var isSaved = CreateProduct.isSavedPhoto(item);
                var url = isLocal ? CreateProduct.createPreviewUrl(item.file) : CreateProduct.getPhotoUrl(item.photo);
                var title = isLocal ? item.file.name : CreateProduct.getPhotoName(item.photo);
                var isPrimary = CreateProduct.isPrimaryPhoto(item);

                if (!url) {
                    return;
                }

                container.appendChild(CreateProduct.createImageColumn({
                    url: url,
                    title: title,
                    caption: isLocal ? item.file.name : null,
                    isPrimary: isPrimary,
                    canSetPrimary: isSaved && !isPrimary,
                    canPreview: isSaved,
                    imageTitle: isSaved
                        ? (isPrimary
                            ? CreateProduct.values.labels.primaryImage
                            : CreateProduct.values.labels.setPrimaryImage)
                        : CreateProduct.values.labels.viewImage,
                    onImageClick: isSaved
                        ? function () { CreateProduct.setPrimaryPhoto(item); }
                        : function () { CreateProduct.showImagePreview(url, title); },
                    onSetPrimary: function () { CreateProduct.setPrimaryPhoto(item); },
                    onPreview: function () { CreateProduct.showImagePreview(url, title); },
                    onRemove: CreateProduct.canRemoveImage(item)
                        ? function () { CreateProduct.removeImage(item); }
                        : null
                }));
            });
        },

        createPreviewUrl: function (file) {
            var url = URL.createObjectURL(file);
            CreateProduct.values.previewUrls.push(url);

            return url;
        },

        appendValue: function (formData, elementId, fieldName) {
            var element = document.getElementById(elementId);

            if (!element) {
                return;
            }

            formData.append(fieldName, element.value);
        },

        appendProductDetails: function (formData) {
            CreateProduct.appendValue(formData, "shortDescription", "shortDescription");
            CreateProduct.appendValue(formData, "price", "price");
            CreateProduct.appendValue(formData, "priceUnit", "priceUnit");
            CreateProduct.appendValue(formData, "availabilityType", "availabilityType");
            CreateProduct.appendValue(formData, "minQuantity", "minQuantity");
            CreateProduct.appendValue(formData, "maxQuantity", "maxQuantity");
            CreateProduct.appendValue(formData, "sku", "sku");
            CreateProduct.appendValue(formData, "parentId", "parentId");
        },

        appendDiscount: function (formData) {
            var hasDiscount = document.getElementById("hasDiscount").checked;

            formData.append("hasCurrentDiscount", hasDiscount ? "true" : "false");

            if (!hasDiscount) {
                return;
            }

            var discountPrice = document.getElementById("discountPrice").value;
            var discountStartDate = document.getElementById("discountStartDate").value;
            var discountEndDate = document.getElementById("discountEndDate").value;

            if (discountPrice) {
                formData.append("discountPrice", discountPrice);
            }

            if (discountStartDate) {
                formData.append("discountStartDate", discountStartDate);
            }

            if (discountEndDate) {
                formData.append("discountEndDate", discountEndDate);
            }
        },

        save: async function () {

            Shared.setLoading(true);

            var title = document.getElementById("title").value;
            var description = document.getElementById("descriptionEditor").value;

            var tags = CreateProduct.values.tagify.value.map(function (x) { return x.value })

            var formData = new FormData();

            formData.append("title", title);
            formData.append("description", description);

            tags.forEach(function (tag) {
                formData.append("tags", tag);
            });

            CreateProduct.appendProductDetails(formData);
            CreateProduct.appendDiscount(formData);

            if (CreateProduct.values.product && CreateProduct.values.product.id) {
                formData.append("id", CreateProduct.values.product.id);
            }

            if (CreateProduct.values.primaryPhotoId) {
                formData.append("primaryPhotoId", CreateProduct.values.primaryPhotoId);
            }

            CreateProduct.getPendingImages().forEach(function (file) {
                formData.append("images", file);
            });

            CreateProduct.values.removedPhotoIds.forEach(function (photoId) {
                formData.append("removedPhotoIds", photoId);
            });

            var deliveryTypes = {};

            if (document.querySelector("#deliverySelfPickup").checked) {
                deliveryTypes.selfPickup = {
                    supplierAddressId: document.querySelector("#supplierAddress").value
                };
            }

            if (document.querySelector("#deliverySupplier").checked) {

                deliveryTypes.supplierDelivery = {
                    items: CreateProduct.getDeliveryItems()
                }
            }

            formData.append("deliveryTypes", JSON.stringify(deliveryTypes));

            if (document.querySelector(".category-check:checked").value) {
                formData.append("categoryId", document.querySelector(".category-check:checked").value);
            }

            const spec = [];

            document.querySelectorAll(".kv-row").forEach(row => {
                const key = row.querySelector('.kv-key').value.trim();
                const value = row.querySelector('.kv-value').value;

                if (key !== '') {
                    spec.push({ key: key, value: value });
                }
            });

            formData.append("specification", JSON.stringify(spec));

            const response = await window.appFetch(CreateProduct.urls.saveProductUrl, {
                method: "POST",
                body: formData
            });

            formData.append("categoryId", CreateProduct.values.categoryId)

            if (!response.ok) {

            }

            var result = await response.json();

            if (result.isSuccess) {
                CreateProduct.values.removedPhotoIds = [];
                CreateProduct.markImagesUploaded();
            }

            Shared.setLoading(false);

        },

        initCategories: function () {
            const tree = new CategoryTree(
                document.getElementById("tree"),
                CreateProduct.values.categories,
                {
                    onChange(id, node) {
                        // statusEl.textContent = node ? `${node.name} (${id}; ${node.parentPath})` : "none";
                        CreateProduct.values.categoryId = id;
                    },
                },
            );

            if (CreateProduct.values.product && CreateProduct.values.product.category.id) {
                tree.select(product.category.id);
            }
        },

        addSpecRow: function (key = '', value = '') {
            const row = document.createElement('div');
            row.className = 'kv-row';

            row.innerHTML = `<div class="row mt-3">
        <div class="col-lg-5"><input type="text" class="form-control kv-key" placeholder="Key" value="${key}"></div>
        <div class="col-lg-5"><input type="text" class="form-control kv-value" placeholder="Value" value="${value}"></div>
        <div class="col-lg-1"><a class="btn btn-secondary remove-btn">X</a></div>
        </div>`;

            // Remove row handler
            row.querySelector('.remove-btn').addEventListener('click', () => {
                row.remove();
            });

            document.querySelector("#kv-container").appendChild(row);
        },

        createDeliveryTypeOptions: function (selected) {
            return CreateProduct.values.supplierDeliveryTypes.map(function (item) {
                var isSelected = String(item.value) === String(selected);

                return `<option value="${item.value}"${isSelected ? " selected" : ""}>${item.text}</option>`;
            }).join("");
        },

        createCountryOptions: function (selected) {
            return CreateProduct.values.countries.map(function (item) {
                var isSelected = String(item.id) === String(selected);

                return `<option value="${item.id}"${isSelected ? " selected" : ""}>${item.name}</option>`;
            }).join("");
        },

        createRegionOptions: function (countryId, selected) {
            var regions = CreateProduct.values.regions.filter(function (item) {
                return String(item.countryId) === String(countryId) || item.countryId === "0";
            });

            return regions.map(function (item) {
                var isSelected = String(item.id) === String(selected);

                return `<option value="${item.id}"${isSelected ? " selected" : ""}>${item.name}</option>`;
            }).join("");
        },

        createCityOptions: function (regionId, selected) {
            var cities = CreateProduct.values.cities.filter(function (item) {
                return String(item.regionId) === String(regionId) || item.regionId === "0";
            });

            return cities.map(function (item) {
                var isSelected = String(item.id) === String(selected);

                return `<option value="${item.id}"${isSelected ? " selected" : ""}>${item.name}</option>`;
            }).join("");
        },

        addDeliveryRow: function (data) {
            data = data || {};

            if (!data.countryId && CreateProduct.values.countries.length) {
                data.countryId = CreateProduct.values.countries[0].id;
            }

            if (!data.price) {
                data.price = "0";
            }

            if (!data.comment) {
                data.comment = "";
            }

            const row = document.createElement('div');
            row.className = 'delivery-row mt-3';

            row.innerHTML = `<h3>DeliveryType</h3><div class="row g-3 align-items-end">
        <div class="col-12 col-md-2">
            <label>${ClientResources.productDetails.supplierDeliveryType}
                <select class="form-select delivery-type" id="deliveryCountry">${CreateProduct.createDeliveryTypeOptions(data.deliveryType)}</select>
            </label>
        </div>
        <div class="col-12 col-md-3">
            <select class="form-control delivery-country">${CreateProduct.createCountryOptions(data.countryId)}</select>
        </div>
        <div class="col-12 col-md-3">
            <select class="form-control delivery-region">${CreateProduct.createRegionOptions(data.countryId, data.regionId)}</select>
        </div>
        <div class="col-12 col-md-2">
            <select class="form-control delivery-city">${CreateProduct.createCityOptions(data.regionId, data.cityId)}</select>
        </div>
        <div class="col-12 col-md-1">
            <input type="text" class="form-control delivery-price" value="${data.price}" />
        </div>
        <div class="col-12 col-md-1">
            <a class="btn btn-secondary remove-btn w-100">X</a>
        </div>
        <label>Comment
            <div class="col-12 col-md-12"><textarea class="w-100 form-control delivery-comment">${data.comment}</textarea>
        </label>
        </div>`;

            var countrySelect = row.querySelector('.delivery-country');
            var regionSelect = row.querySelector('.delivery-region');
            var citySelect = row.querySelector('.delivery-city');
            // var price = row.querySelector('.delivery-price');

            countrySelect.addEventListener('change', function () {
                regionSelect.innerHTML = CreateProduct.createRegionOptions(this.value, null);
                citySelect.innerHTML = CreateProduct.createCityOptions(regionSelect.value, null);
            });

            regionSelect.addEventListener('change', function () {
                citySelect.innerHTML = CreateProduct.createCityOptions(this.value, null);
            });

            row.querySelector('.remove-btn').addEventListener('click', function () {
                row.remove();
            });

            document.querySelector("#delivery-container").appendChild(row);
        },

        getDeliveryItems: function () {
            const items = [];

            document.querySelectorAll("#delivery-container .delivery-row").forEach(row => {
                const deliveryType = row.querySelector('.delivery-type').value;
                const regionId = row.querySelector('.delivery-region').value;
                const cityId = row.querySelector('.delivery-city').value;
                const price = row.querySelector('.delivery-price').value;
                const comment = row.querySelector('.delivery-comment').value;
                if (deliveryType === '') {
                    return;
                }

                items.push({
                    deliveryType: Number(deliveryType),
                    regionId: regionId !== '' ? regionId : null,
                    cityId: cityId !== '' ? cityId : null,
                    price: price,
                    comment: comment
                });
            });

            return items;
        }

    }

})();