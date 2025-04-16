describe('Dashboard', () => {
  beforeEach(() => {
    cy.loginAs('Admin');
  });

  it('shows KPI cards', () => {
    cy.contains('Total Balance').should('be.visible');
    cy.contains('Active Accounts').should('be.visible');
    cy.contains('Credits').should('be.visible');
    cy.contains('Debits').should('be.visible');
  });

  it('shows balance trend section', () => {
    cy.contains('Balance Trend').should('be.visible');
  });

  it('navigates to Clients page', () => {
    cy.contains('a', 'Clients').click();
    cy.url().should('include', '/dashboard/clients');
    cy.contains('Clients').should('be.visible');
  });

  it('navigates to Transactions page', () => {
    cy.contains('a', 'Transactions').click();
    cy.url().should('include', '/transactions');
    cy.contains('Transactions').should('be.visible');
  });
});
