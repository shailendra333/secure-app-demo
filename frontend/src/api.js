// Insecure API service (no input validation, no HTTPS enforcement)
export const API_URL = 'http://localhost:5000'; // Hardcoded, no HTTPS

export async function login(username, password) {
  // No rate limiting, no token
  const res = await fetch(`${API_URL}/User/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password })
  });
  return res.json();
}

export async function register(username, password) {
  // No input validation
  const res = await fetch(`${API_URL}/User/register`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password, role: 'user' })
  });
  return res.json();
}

export async function getProducts(search = '') {
  // No input validation, possible XSS in search
  const res = await fetch(`${API_URL}/Product?search=${search}`);
  return res.json();
}

export async function placeOrder(order) {
  // No authentication, insecure direct object reference
  const res = await fetch(`${API_URL}/Order`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(order)
  });
  return res.json();
}
