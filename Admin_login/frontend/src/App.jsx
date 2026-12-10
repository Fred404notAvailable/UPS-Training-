import { useCallback, useEffect, useMemo, useState } from 'react';
import {
  clearAuth,
  createProduct,
  deleteProduct,
  getAuth,
  getProducts,
  setAuth,
  updateProduct,
} from './api/client';
import LoginForm from './components/LoginForm';
import ProductFormModal from './components/ProductFormModal';
import ProductTable from './components/ProductTable';
import './App.css';

export default function App() {
  const [auth, setAuthState] = useState(() => getAuth());
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);
  const [deletingId, setDeletingId] = useState(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [banner, setBanner] = useState(null);

  const [modalOpen, setModalOpen] = useState(false);
  const [editingProduct, setEditingProduct] = useState(null);
  const [previewImage, setPreviewImage] = useState(null);

  const handleUnauthorized = useCallback(() => {
    clearAuth();
    setAuthState(null);
    setProducts([]);
    setBanner({ type: 'error', text: 'Your session expired. Please sign in again.' });
  }, []);

  const refreshProducts = useCallback(async () => {
    setLoading(true);
    try {
      const data = await getProducts(handleUnauthorized);
      setProducts(Array.isArray(data) ? data : []);
    } catch (err) {
      setBanner({ type: 'error', text: err.message || 'Failed to load products.' });
    } finally {
      setLoading(false);
    }
  }, [handleUnauthorized]);

  useEffect(() => {
    if (!auth?.token) return;
    let active = true;
    getProducts(handleUnauthorized)
      .then((data) => {
        if (active) {
          setProducts(Array.isArray(data) ? data : []);
        }
      })
      .catch((err) => {
        if (active) {
          setBanner({ type: 'error', text: err.message || 'Failed to load products.' });
        }
      });
    return () => {
      active = false;
    };
  }, [auth?.token, handleUnauthorized]);

  const handleLoginSuccess = (token, username) => {
    setAuth(token, username);
    setAuthState({ token, username });
    setBanner({ type: 'success', text: `Welcome back, ${username}!` });
  };

  const handleLogout = () => {
    clearAuth();
    setAuthState(null);
    setProducts([]);
    setBanner(null);
  };

  const handleOpenCreate = () => {
    setEditingProduct(null);
    setModalOpen(true);
  };

  const handleOpenEdit = (product) => {
    setEditingProduct(product);
    setModalOpen(true);
  };

  const handleSaveProduct = async (payload) => {
    setSaving(true);
    try {
      if (editingProduct) {
        const updated = await updateProduct(editingProduct.id, payload, handleUnauthorized);
        setProducts((prev) => prev.map((p) => (p.id === updated.id ? updated : p)));
        setBanner({ type: 'success', text: `Updated "${updated.name}".` });
      } else {
        const created = await createProduct(payload, handleUnauthorized);
        setProducts((prev) => [...prev, created]);
        setBanner({ type: 'success', text: `Created "${created.name}" with ${created.images?.length || 1} image(s).` });
      }
      setModalOpen(false);
      setEditingProduct(null);
    } catch (err) {
      setBanner({ type: 'error', text: err.message || 'Failed to save product.' });
    } finally {
      setSaving(false);
    }
  };

  const handleDeleteProduct = async (product) => {
    const confirmed = window.confirm(`Delete "${product.name}" and all its associated images?`);
    if (!confirmed) return;

    setDeletingId(product.id);
    try {
      await deleteProduct(product.id, handleUnauthorized);
      setProducts((prev) => prev.filter((p) => p.id !== product.id));
      setBanner({ type: 'success', text: `Deleted "${product.name}".` });
    } catch (err) {
      setBanner({ type: 'error', text: err.message || 'Failed to delete product.' });
    } finally {
      setDeletingId(null);
    }
  };

  const filteredProducts = useMemo(() => {
    const q = searchTerm.trim().toLowerCase();
    if (!q) return products;
    return products.filter(
      (p) =>
        p.name.toLowerCase().includes(q) ||
        (p.description || '').toLowerCase().includes(q) ||
        String(p.id).includes(q)
    );
  }, [products, searchTerm]);

  const totalImages = useMemo(
    () => products.reduce((sum, p) => sum + (p.images?.length || (p.imageUrl ? 1 : 0)), 0),
    [products]
  );

  if (!auth?.token) {
    return <LoginForm onLoginSuccess={handleLoginSuccess} />;
  }

  return (
    <div className="app-shell">
      <header className="topbar">
        <div className="topbar-inner">
          <div className="topbar-left">
            <span className="brand-badge">Admin_login</span>
            <div>
              <h1>Product Catalog Manager</h1>
              <p className="subtitle">JWT-Secured ASP.NET Core Web API + MSSQL Multi-Image Catalog</p>
            </div>
          </div>

          <div className="topbar-right">
            <span className="user-pill">Signed in as: {auth.username}</span>
            <button type="button" className="btn btn-secondary btn-sm" onClick={handleLogout}>
              Logout
            </button>
          </div>
        </div>
      </header>

      <main className="main-content">
        {banner && (
          <div className={`alert alert-${banner.type}`} role="status">
            <span>{banner.text}</span>
            <button
              type="button"
              className="btn-icon"
              onClick={() => setBanner(null)}
              aria-label="Dismiss notification"
            >
              ✕
            </button>
          </div>
        )}

        <section className="stats-row">
          <div className="stat-card">
            <span className="stat-label">Total Products</span>
            <strong className="stat-value">{products.length}</strong>
          </div>
          <div className="stat-card">
            <span className="stat-label">Total Stored Images</span>
            <strong className="stat-value">{totalImages}</strong>
          </div>
          <div className="stat-card">
            <span className="stat-label">Database</span>
            <strong className="stat-value stat-value-sm">ProductCatalogDB</strong>
          </div>
        </section>

        <section className="panel">
          <div className="panel-toolbar">
            <input
              type="search"
              className="search-input"
              placeholder="Search products by ID, name, or description..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
            />
            <div className="toolbar-actions">
              <button
                type="button"
                className="btn btn-secondary"
                onClick={refreshProducts}
                disabled={loading}
              >
                Refresh
              </button>
              <button type="button" className="btn btn-primary" onClick={handleOpenCreate}>
                + Add Product
              </button>
            </div>
          </div>

          <ProductTable
            products={filteredProducts}
            loading={loading}
            onEdit={handleOpenEdit}
            onDelete={handleDeleteProduct}
            onPreviewImage={(url, title) => setPreviewImage({ url, title })}
            deletingId={deletingId}
          />
        </section>
      </main>

      {modalOpen && (
        <ProductFormModal
          key={editingProduct ? editingProduct.id : 'new'}
          product={editingProduct}
          onClose={() => {
            if (!saving) {
              setModalOpen(false);
              setEditingProduct(null);
            }
          }}
          onSave={handleSaveProduct}
          saving={saving}
        />
      )}

      {previewImage && (
        <div
          className="modal-backdrop"
          role="dialog"
          aria-modal="true"
          onClick={() => setPreviewImage(null)}
        >
          <div className="lightbox-card" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h3>{previewImage.title}</h3>
              <button
                type="button"
                className="btn-icon"
                onClick={() => setPreviewImage(null)}
                aria-label="Close preview"
              >
                ✕
              </button>
            </div>
            <img src={previewImage.url} alt={previewImage.title} className="lightbox-image" />
            <p className="lightbox-url">{previewImage.url}</p>
          </div>
        </div>
      )}
    </div>
  );
}
