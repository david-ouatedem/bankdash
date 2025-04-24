describe('Transactions', () => {
  beforeEach(() => {
    cy.loginAs('Admin');
    cy.contains('a', 'Transactions').click();
    cy.url().should('include', '/transactions');
  });

  it('shows filters panel', () => {
    cy.contains('Filters').should('be.visible');
    cy.get('input[type="date"]').should('have.length.at.least', 2);
  });

  it('shows Export CSV button', () => {
    cy.contains('Export CSV').should('be.visible');
  });

  it('can apply type filter', () => {
    cy.get('[data-testid]').first().then(() => {
      // Select "Credit" type
      cy.contains('All').click();
      cy.contains('Credit').click({ force: true });
      cy.contains('Apply').click();
    });
  });

  it('shows pagination controls', () => {
    cy.get('button').filter(':contains("Page")').should('not.exist');
    cy.contains(/Page \d+ of \d+/).should('be.visible');
  });
});
