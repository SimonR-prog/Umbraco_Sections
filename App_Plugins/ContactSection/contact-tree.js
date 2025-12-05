import { LitElement, html } from "@umbraco-cms/backoffice/external/lit";
import { fetchAllContactRequests } from "./contact-actions.js";
import { contactSectionStyles } from "./contact-section.styles.js";

class ContactTree extends LitElement {

    static styles = contactSectionStyles;

    static properties = {
        items: { type: Array },
        selectedId: { type: Number }
    };

    constructor() {
        super();
        this.items = [];
        this.selectedId = null;
        this.loadContact();
        this.lang = this.findLanguage();
    }

    findLanguage() {
        const foundLanguage = document.documentElement.lang;

        return foundLanguage.toLowerCase().startsWith("sv") ? "sv" : "en";
    }

    translator(key) {
        const translation = {
            en: {
                loadError: "Failed to load contact requests."
            },
            sv: {
                loadError: "Fel vid laddning av meddelanden."
            }
        };
        return translation[this.lang]?.[key] || translation.en[key] || key;
    }

    async loadContact() {
        try {
            this.items = await fetchAllContactRequests();
            this.requestUpdate();
        } catch (error) {
            console.error("Failed to load in any contact.", error)
        }
        //console.log(this.items);
    }

    handleSelect(item) {
        this.selectedId = item.id;
        this.dispatchEvent(new CustomEvent('contact-selected', {
            detail: { contactId: item.id, contact: item },
            bubbles: true,
            composed: true
        }));
    }

    render() {
        if (!this.items || this.items.length === 0) {
            return html`<p>${this.translator("loadError")}</p>`;
        }

        return html`
            <ul class="contact-list">
                ${this.items.map(
            item => html`
                            <li class="contact-item ${this.selectedId === item.id ? "active" : ""} ${item.hasResponded ? "done-responding" : ""}"
                            @click=${() => this.handleSelect(item)}>
                                <span class="item-text">
                                    ${item.submittedAt.slice(0, 10)}
                                </span>
                            </li>
                        `
        )}
            </ul>
        `
    }
}

customElements.define("contact-tree", ContactTree);
export default ContactTree;