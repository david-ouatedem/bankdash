// In-memory token store — not localStorage, lives in JS heap
let _token: string | null = null;

export const AccessTokenStore = {
  get: () => _token,
  set: (token: string) => { _token = token; },
  clear: () => { _token = null; },
};
