import { UmbElementMixin } from "@umbraco-cms/backoffice/element-api";
import { html, css, LitElement } from "@umbraco-cms/backoffice/external/lit";
import "./contact-tree.js";
import "./contact-workspace.js";

class ContactSectionView extends UmbElementMixin(LitElement) {

    static styles = css`
      :host {
        display: block;
        box-sizing: border-box;
        height: 100%;

        --white: #ffffff;
        --pink: #f5c1bc;
        --pink-hover: #f8d6d3;

        --grey: #f3f3f5;
        --grey-darker: #d8d7d9;
        --grey-hover: #fafafa;

        --green: #0b8152;
        --green-hover: #0d9b62;

        --red: #d42054;
        --red-hover: #e23c6b;

        --black: #060606;
        --blue-hover: #3747bd;
      }

      .layout {
        display: grid;
        grid-template-columns: 320px 1fr;
        height: 100%;
        box-sizing: border-box;
        border: 1px solid var(--grey);
      }

      .tree {
        border-right: 1px solid var(--grey-darker);
        box-sizing: border-box;
        overflow: auto;
        background-color: var(--white);
      }

      .workspace {
        padding: 1rem;
        box-sizing: border-box;
        overflow: auto;
      }
      .tree-header{
          padding: 1rem;
      }
      .tree-header h3{
          margin: 0;
          font-size: 0.9rem;
          font-weight: 600;
          color: var(--black);
      }
    `;

    constructor() {
        super();
        this.addEventListener('contact-selected', this.handleContactSelected.bind(this));
        this.addEventListener('contact-deleted', this.handleContactDeleted.bind(this));
        this.addEventListener('contact-responded', this.handleResponseSent.bind(this));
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
            },
            sv: {
                sectionName: "Kontakt",
            }
        };
        return translation[this.lang]?.[key] || translation.en[key] || key;
    }

    handleContactSelected(event) {
        const workspace = this.shadowRoot.querySelector('contact-workspace');
        if (workspace) {
            workspace.loadContact(event.detail.ContactId);
        }
    }

    handleContactDeleted() {
        const tree = this.shadowRoot.querySelector('contact-tree');
        if (tree) {
            tree.loadContact();
        }
    }

    handleResponseSent() {
        const tree = this.shadowRoot.querySelector('contact-tree');
        if (tree) {
            tree.loadContact();
        }
    }

    render() {
        return html`
          <div class="layout">
            <div class="tree">
            <div class="tree-header">
                <h3>${this.translator("sectionName")}</h3>
            </div>
              <contact-tree></contact-tree>
            </div>
            <div class="workspace">
              <contact-workspace></contact-workspace>
            </div>
          </div>
        `;
    }
}

customElements.define("contact-section-view", ContactSectionView);
export default ContactSectionView;