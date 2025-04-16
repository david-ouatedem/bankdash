describe('Authentication', () => {
  it('shows login page at /login', () => {
    cy.visit('/login');
    cy.contains('Sign in').should('be.visible');
    cy.get('input[type="email"]').should('exist');
    cy.get('input[type="password"]').should('exist');
  });

  it('redirects unauthenticated users from /dashboard to /login', () => {
    cy.visit('/dashboard');
    cy.url().should('include', '/login');
  });

  it('shows error toast on invalid credentials', () => {
    cy.visit('/login');
    cy.get('input[type="email"]').type('bad@bankdash.com');
    cy.get('input[type="password"]').type('wrongpassword');
    cy.get('button[type="submit"]').click();
    cy.contains(/login failed|invalid/i).should('be.visible');
  });

  it('Admin can log in and reach dashboard', () => {
    cy.loginAs('Admin');
    cy.url().should('include', '/dashboard');
    cy.contains('Dashboard').should('be.visible');
  });

  it('Admin sees administration nav links', () => {
    cy.loginAs('Admin');
    cy.contains('Administration').should('be.visible');
    cy.contains('User Management').should('be.visible');
    cy.contains('Activity Logs').should('be.visible');
  });

  it('can log out and redirect to /login', () => {
    cy.loginAs('Admin');
    cy.contains('button', /admin@bankdash\.com/i).click();
    cy.contains('Sign out').click();
    cy.url().should('include', '/login');
  });
});
