import { css } from "@umbraco-cms/backoffice/external/lit";

export const contactSectionStyles = css`
:host {
        --white: #ffffff;
        --pink: #f5c1bc;

        --grey: #f3f3f5;
        --grey-hover: #fafafa;

        --green: #0b8152;
        --green-hover: #0d9b62;
        --green-darker: #2e6f40;

        --red: #d42054;
        --red-hover: #e23c6b;

        --black: #060606;
        --blue-hover: #3747bd;
      }
    
  .message-box {
    padding: 1rem;
    background: #fff;
    border-radius: 6px;
    margin-bottom: 1rem;
    border: 1px solid #ddd;
  }

  .actions {
    display: flex;
    gap: 1rem;
  }

  button.send-button {
    background: var(--green);
    color: white;
    border: none;
    padding: 0.5rem 1rem;
    border-radius: 4px;
    cursor: pointer;
  }

  button.send-button:hover {
    background: var(--green-hover);
  }

  button.delete-button {
    background: var(--red);
    color: white;
    border: none;
    padding: 0.5rem 1rem;
    border-radius: 4px;
    cursor: pointer;
  }

  button.delete-button:hover {
    background: var(--red-hover);
  }

  textarea {
    width: 100%;
    height: 120px;
    margin-bottom: 1rem;
    padding: 0.5rem;
    border: 1px solid #ddd;
    border-radius: 4px;
    font-family: inherit;
    resize: vertical;
  }

  .contact-list {
    list-style: none;
    padding: 0;
    margin: 0;
  }

  .contact-item {
    width: 100%;
    padding: 0.5rem;
    cursor: pointer;
    background: var(--white);
    transition: 0.3s ease;
  }

  .contact-item:hover {
    background: var(--grey-hover);
    color: var(--blue-hover);
  }
  
  .contact-item:active {
      background: var(--pink);
  }
  .contact-item.active {
    background: var(--pink);
    font-weight: 500;
  }

  .contact-item.active:hover {
    background: var(--pink-hover);
    color: var(--black);
  }
  .item-text{
      margin-left: 20px;
  }

  .contact-item.done-responding{
      background: var(--green);
      color: var(--white);
  }
  .contact-item.done-responding:hover{
      background: var(--green-hover);
      color: var(--white);
  }

  .contact-item:active.done-responding {
    background: var(--green-darker);
    font-weight: 500;
  }
  .contact-item.active.done-responding {
    background: var(--green-darker);
    font-weight: 500;
  }

  .contact-item.active.done-responding:hover {
    background: var(--green-hover);
    color: var(--black);
  }
`;