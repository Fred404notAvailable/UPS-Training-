const API_BASE = import.meta.env.VITE_API_BASE_URL || '';
const TOKEN_KEY = 'admin_login_jwt';
const USER_KEY = 'admin_login_username';

export function getAuth() {
  const token = localStorage.getItem(TOKEN_KEY);
  const username = localStorage.getItem(USER_KEY) || 'admin';
  return token ? { token, username } : null;
}

export function setAuth(token, username) {
  localStorage.setItem(TOKEN_KEY, token);
  localStorage.setItem(USER_KEY, username || 'admin');
}

export function clearAuth() {
  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(USER_KEY);
}

async function request(path, options = {}, onUnauthorized) {
  const auth = getAuth();
  const headers = {
    'Content-Type': 'application/json',
    ...(options.headers || {}),
  };

  if (auth?.token) {
    headers.Authorization = `Bearer ${auth.token}`;
  }

  const response = await fetch(`${API_BASE}${path}`, {
    ...options,
    headers,
  });

  if (response.status === 401) {
    if (onUnauthorized) {
      onUnauthorized();
    }
    const errBody = await safeJson(response);
    throw new Error(errBody?.message || 'Unauthorized. Please sign in again.');
  }

  if (!response.ok) {
    const errBody = await safeJson(response);
    throw new Error(errBody?.message || `Request failed (${response.status})`);
  }

  if (response.status === 204) {
    return null;
  }

  return safeJson(response);
}

async function safeJson(response) {
  const text = await response.text();
  if (!text) return null;
  try {
    return JSON.parse(text);
  } catch {
    return null;
  }
}

export async function loginAdmin(username, password) {
  const data = await request('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
  });
  return data;
}

export function getProducts(onUnauthorized) {
  return request('/api/products', { method: 'GET' }, onUnauthorized);
}

export function createProduct(payload, onUnauthorized) {
  return request(
    '/api/products',
    {
      method: 'POST',
      body: JSON.stringify(payload),
    },
    onUnauthorized
  );
}

export function updateProduct(id, payload, onUnauthorized) {
  return request(
    `/api/products/${id}`,
    {
      method: 'PUT',
      body: JSON.stringify(payload),
    },
    onUnauthorized
  );
}

export function deleteProduct(id, onUnauthorized) {
  return request(
    `/api/products/${id}`,
    {
      method: 'DELETE',
    },
    onUnauthorized
  );
}
