/// <reference types="cypress" />

declare global {
  namespace Cypress {
    interface Chainable {
      loginAs(role: 'Admin' | 'Analyst' | 'Auditor'): Chainable<void>;
    }
  }
}

const credentials: Record<string, { email: string; password: string }> = {
  Admin: {
    email: Cypress.env('ADMIN_EMAIL') || 'admin@bankdash.com',
    password: Cypress.env('ADMIN_PASSWORD') || 'Admin@123!',
  },
  Analyst: {
    email: Cypress.env('ANALYST_EMAIL') || 'analyst@bankdash.com',
    password: Cypress.env('ANALYST_PASSWORD') || 'Analyst@123!',
  },
  Auditor: {
    email: Cypress.env('AUDITOR_EMAIL') || 'auditor@bankdash.com',
    password: Cypress.env('AUDITOR_PASSWORD') || 'Auditor@123!',
  },
};

Cypress.Commands.add('loginAs', (role) => {
  const creds = credentials[role];
  cy.visit('/login');
  cy.get('input[type="email"]').type(creds.email);
  cy.get('input[type="password"]').type(creds.password);
  cy.get('button[type="submit"]').click();
  cy.url().should('include', '/dashboard');
});
