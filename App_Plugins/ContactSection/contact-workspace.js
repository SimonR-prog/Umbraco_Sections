import { LitElement, html } from "@umbraco-cms/backoffice/external/lit";
import { fetchAContactRequest, deleteContact, sendResponse } from "./contact-actions.js";
import { contactSectionStyles } from "./contact-section.styles.js";

class ContactWorkspace extends LitElement {
    static styles = contactSectionStyles;

    static properties = {
        contact: { type: Object },
        lang: { type: String }
    };

    constructor() {
        super();
        this.contact = null;
        this.lang = this.findLanguage();
    }

    findLanguage() {
        const foundLanguage = document.documentElement.lang;

        return foundLanguage.toLowerCase().startsWith("sv") ? "sv" : "en";
    }

    translator(key) {
        const translation = {
            en: {
                sectionName: "Contact",
                select: "Select a message to open from the menu.",
                notFound: "No contact found.",
                date: "Date: ",
                respondPlaceholder: "Write a response here..",
                sendResponse: "Send Response",
                deleteContact: "Delete",
                loadError: "Failed to load contact."
            },
            sv: {
                sectionName: "Återkoppling",
                select: "Välj ett meddelande att öppna från menyn.",
                notFound: "Det finns inga meddelanden.",
                date: "Datum: ",
                respondPlaceholder: "Skriv ditt svar här..",
                sendResponse: "Skicka svar",
                deleteContact: "Ta bort",
                loadError: "Fel vid laddning av meddelanden."
            }
        };

        return translation[this.lang]?.[key] || translation.en[key] || key;
    }

    async loadContact(id) {
        this.contact = await fetchAContactRequest(id);
        this.requestUpdate();
    }

    async handleDelete() {
        await deleteContactRequest(this.contact.id);
        this.contact = null;
        this.requestUpdate();

        this.dispatchEvent(new CustomEvent('contact-deleted', {
            bubbles: true,
            composed: true
        }));
    }

    async handleRespond() {
        const textarea = this.renderRoot.querySelector("#response-text");
        await sendResponse(this.contact.id, textarea.value);
        this.contact = null;
        this.requestUpdate();
        this.dispatchEvent(new CustomEvent('contact-responded', {
            bubbles: true,
            composed: true
        }));
    }

    render() {
        if (!this.contact) {
            return html`<p>${this.translator("select")}</p>`;
        }

        return html`
            <div class="message-box">
                <h3>${this.translator("date")} ${this.contact.submittedAt.slice(0, 10)}</h3>
                <p>${this.contact.message}</p>
            </div>
        
            ${this.contact.respond ? html`
                <textarea id="response-text" placeholder=${this.translator("respondPlaceholder")}></textarea>
            
                <div class="actions">
                    <button class="send-button" @click=${this.handleRespond}>${this.translator("sendResponse")}</button>
                    <button class="delete-button" @click=${this.handleDelete}>${this.translator("deleteContact")}</button>
                </div>
            `
                : html`
                <div class="actions">
                    <button class="delete-button" @click=${this.handleDelete}>${this.translator("deleteContact")}</button>
                </div>
            `}
        `;
    }
}

customElements.define("contact-workspace", ContactWorkspace);