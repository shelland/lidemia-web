const CHEVRON_SVG = `
                    <svg viewBox="0 0 24 24" width="16" height="16" aria-hidden="true" focusable="false">
                        <path d="M9 6l6 6-6 6" fill="none" stroke="currentColor" stroke-width="2"
                            stroke-linecap="round" stroke-linejoin="round" />
                    </svg>`;

class CategoryTree {
    /**
     * @@param { HTMLElement } root      container element
* @@param {Array}       data      [{id, name, children ?: [...]}]
* @@param {Object}      options
*   selectedId  – leaf id checked at start
*   onChange(id, node) – called when the single selection changes (node is null when cleared)
*   onToggle(id, expanded)
*/
    constructor(root, data, options = {}) {
        const {
            selectedId = null,
            onChange = () => { },
            onToggle = () => { },
        } = options;

        this.root = root;
        this.data = data;
        this.onChange = onChange;
        this.onToggle = onToggle;

        this.checkedId = null;
        this.nodes = new Map(); // id -> entry {node, li, row, toggle, childList, parentId, ... }
        this.checkboxes = new Map(); // leaf id -> <input type="checkbox">
        this.uid = Math.random().toString(36).slice(2, 7);
        this.groupSeq = 0;

        this.render();

        this.root.addEventListener("click", this.handleClick);
        this.root.addEventListener("change", this.handleChange);
        this.root.addEventListener("keydown", this.handleKeydown);

        if (selectedId !== null) this.select(selectedId, { silent: true });
    }

    /* ---------------------------- rendering ---------------------------- */

    render() {
        this.root.textContent = "";
        this.nodes.clear();
        this.checkboxes.clear();
        this.root.appendChild(this.buildList(this.data, null));
    }

    buildList(nodes, parentId) {
        const ul = document.createElement("ul");
        ul.className = "tree-list";
        for (const node of nodes)
            ul.appendChild(this.buildNode(node, parentId));
        return ul;
    }

    buildNode(node, parentId) {
        const children = Array.isArray(node.children) ? node.children : [];
        const hasChildren = children.length > 0;

        const li = document.createElement("li");
        li.className = "tree-node" + (hasChildren ? " has-children" : "");
        li.dataset.id = node.id;

        const row = document.createElement("div");
        row.className = "node-row";
        li.appendChild(row);

        const entry = {
            node,
            li,
            row,
            hasChildren,
            parentId,
            toggle: null,
            childList: null,
            expanded: false,
        };
        this.nodes.set(node.id, entry);

        if (hasChildren) {
            /* ---- branch node: chevron + label ---- */
            const toggle = document.createElement("button");
            toggle.type = "button";
            toggle.className = "toggle";
            toggle.innerHTML = CHEVRON_SVG;
            toggle.setAttribute("aria-expanded", "false");
            toggle.setAttribute("aria-label", `Expand ${node.name}`);
            row.appendChild(toggle);
            entry.toggle = toggle;

            const label = document.createElement("span");
            label.className = "node-label";
            label.textContent = node.name;
            row.appendChild(label);

            const childList = this.buildList(children, node.id);
            childList.id = `tree-group-${this.uid}-${++this.groupSeq}`;
            childList.hidden = true;
            toggle.setAttribute("aria-controls", childList.id);
            li.appendChild(childList);
            entry.childList = childList;

            // All branches start collapsed. Expansion is driven by selection.
        } else {
            /* ---- leaf node: spacer + checkbox ---- */
            const spacer = document.createElement("span");
            spacer.className = "toggle-spacer";
            spacer.setAttribute("aria-hidden", "true");
            row.appendChild(spacer);

            const label = document.createElement("label");
            label.className = "node-label";

            const checkbox = document.createElement("input");
            checkbox.type = "checkbox";
            // checkbox.className = "node-checkbox";
            checkbox.classList.add("form-check-input", "category-check")
            checkbox.name = "product-category";
            checkbox.value = node.id;
            checkbox.checked = this.checkedId === node.id;
            checkbox.setAttribute("data-parent", node.parentPath);
            const text = document.createElement("span");
            text.className = "node-text";
            text.textContent = node.name;

            label.append(checkbox, text);
            row.appendChild(label);
            this.checkboxes.set(node.id, checkbox);
        }

        return li;
    }

    /* ----------------------------- expanding --------------------------- */

    setExpanded(id, expanded, { silent = false } = {}) {
        const entry = this.nodes.get(id);
        if (!entry || !entry.hasChildren) return;
        if (entry.expanded === expanded) return;

        entry.expanded = expanded;
        entry.childList.hidden = !expanded;
        entry.li.classList.toggle("is-expanded", expanded);
        entry.toggle.setAttribute("aria-expanded", String(expanded));
        entry.toggle.setAttribute(
            "aria-label",
            `${expanded ? "Collapse" : "Expand"} ${entry.node.name}`,
        );

        if (!silent) this.onToggle(id, expanded);
    }

    toggle(id) {
        const entry = this.nodes.get(id);
        if (entry && entry.hasChildren) this.setExpanded(id, !entry.expanded);
    }

    collapseAll() {
        for (const entry of this.nodes.values()) {
            if (entry.hasChildren)
                this.setExpanded(entry.id, false, { silent: true });
        }
    }

    /** Expand every ancestor of a node so it becomes visible. */
    reveal(id) {
        let entry = this.nodes.get(id);
        while (entry && entry.parentId !== null) {
            this.setExpanded(entry.parentId, true, { silent: true });
            entry = this.nodes.get(entry.parentId);
        }
    }

    /* ---------------------------- selection ---------------------------- */

    /**
     * Check a leaf node (pass null to clear). Only one can be checked.
     * Collapses all branches first, then expands only the ancestors of the
     * newly checked leaf — so the expanded set always mirrors the checked path.
     */
    select(id, { silent = false } = {}) {
        if (id !== null && !this.checkboxes.has(id)) return;

        this.checkedId = id;

        for (const [leafId, checkbox] of this.checkboxes) {
            const isChecked = leafId === id;
            checkbox.checked = isChecked;
            this.nodes
                .get(leafId)
                .li.classList.toggle("is-selected", isChecked);
        }

        // Reset expansion, then open just the path to the checked leaf.
        this.collapseAll();
        if (id !== null) this.reveal(id);

        if (!silent) {
            this.onChange(id, id === null ? null : this.nodes.get(id).node);
        }
    }

    getSelected() {
        return this.checkedId;
    }

    /* ----------------------------- events ------------------------------ */

    handleClick = (event) => {
        const row = event.target.closest(".node-row");
        if (!row || !this.root.contains(row)) return;

        const entry = this.nodes.get(row.parentElement.dataset.id);
        if (!entry || !entry.hasChildren) return; // leaves handled by their checkbox

        this.setExpanded(entry.node.id, !entry.expanded);
    };

    handleChange = (event) => {
        const checkbox = event.target;
        if (!checkbox.classList.contains("category-check")) return;

        if (checkbox.checked) {
            this.select(checkbox.value);
        } else {
            // the user unchecked the only checked box → clear selection + collapse all
            this.checkedId = null;
            this.nodes.get(checkbox.value).li.classList.remove("is-selected");
            this.collapseAll();
            this.onChange(null, null);
        }
    };

    handleKeydown = (event) => {
        if (!event.target.classList.contains("toggle")) return;
        const id = event.target.closest(".tree-node").dataset.id;

        if (event.key === "ArrowRight") {
            event.preventDefault();
            this.setExpanded(id, true);
        } else if (event.key === "ArrowLeft") {
            event.preventDefault();
            this.setExpanded(id, false);
        }
    };

    destroy() {
        this.root.removeEventListener("click", this.handleClick);
        this.root.removeEventListener("change", this.handleChange);
        this.root.removeEventListener("keydown", this.handleKeydown);
        this.root.textContent = "";
        this.nodes.clear();
        this.checkboxes.clear();
    }
}