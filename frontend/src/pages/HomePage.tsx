import { useEffect, useState, type ChangeEvent, type FormEvent } from 'react';
import { useAuth } from '../context/AuthContext';
import { getProducts, searchProducts, createProduct } from '../services/products';
import type { Product } from '../types/product';

const emptyForm = { name: '', sku: '', price: '', stock: '', category: '' };

export default function HomePage() {
  const { user, logout } = useAuth();

  const [products, setProducts] = useState<Product[]>([]);
  const [search, setSearch] = useState('');
  const [loadingList, setLoadingList] = useState(false);
  const [listError, setListError] = useState('');

  const [form, setForm] = useState(emptyForm);
  const [saving, setSaving] = useState(false);
  const [formError, setFormError] = useState('');
  const [formSuccess, setFormSuccess] = useState('');

  const fetchProducts = async (term = '') => {
    setLoadingList(true);
    setListError('');
    try {
      const data = term ? await searchProducts(term) : await getProducts();
      setProducts(data);
    } catch (err) {
      setListError(err instanceof Error ? err.message : 'Error al cargar productos');
    } finally {
      setLoadingList(false);
    }
  };

  useEffect(() => {
    void fetchProducts();
  }, []);

  const handleSearch = (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    void fetchProducts(search);
  };

  const handleFormChange = (e: ChangeEvent<HTMLInputElement>) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  const handleCreate = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setSaving(true);
    setFormError('');
    setFormSuccess('');

    try {
      await createProduct({
        name: form.name,
        sku: form.sku,
        price: Number(form.price),
        stock: Number(form.stock),
        category: form.category,
      });

      setFormSuccess('Producto creado exitosamente.');
      setForm(emptyForm);
      await fetchProducts(search);
    } catch (err) {
      setFormError(err instanceof Error ? err.message : 'Error al crear producto');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="home">
      <nav className="navbar">
        <span className="nav-brand">🛍️ PERMODA – Catálogo</span>
        <div className="nav-right">
          <span className="nav-user">{user?.email}</span>
          <button className="btn-logout" onClick={logout}>
            Cerrar sesión
          </button>
        </div>
      </nav>

      <main className="home-content">

        {/* Formulario crear producto */}
        <section className="card">
          <h2>Nuevo producto</h2>
          <form onSubmit={handleCreate} className="form-grid">
            <label>
              <span>Nombre *</span>
              <input name="name" value={form.name} onChange={handleFormChange} required />
            </label>
            <label>
              <span>SKU *</span>
              <input name="sku" value={form.sku} onChange={handleFormChange} required />
            </label>
            <label>
              <span>Precio *</span>
              <input name="price" type="number" min="0" step="0.01" value={form.price} onChange={handleFormChange} required />
            </label>
            <label>
              <span>Stock *</span>
              <input name="stock" type="number" min="0" value={form.stock} onChange={handleFormChange} required />
            </label>
            <label className="full">
              <span>Categoría *</span>
              <input name="category" value={form.category} onChange={handleFormChange} required />
            </label>
            <div className="full">
              <button type="submit" disabled={saving}>
                {saving ? 'Guardando...' : 'Crear producto'}
              </button>
            </div>
          </form>
          {formError ? <div className="message error">{formError}</div> : null}
          {formSuccess ? <div className="message success">{formSuccess}</div> : null}
        </section>

        {/* Búsqueda y tabla */}
        <section className="card">
          <div className="section-header">
            <h2>Productos</h2>
            <form onSubmit={handleSearch} className="search-form">
              <input
                type="text"
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                placeholder="Buscar por nombre o SKU..."
              />
              <button type="submit">Buscar</button>
              {search && (
                <button type="button" onClick={() => { setSearch(''); void fetchProducts(); }}>
                  Limpiar
                </button>
              )}
            </form>
          </div>

          {listError ? <div className="message error">{listError}</div> : null}

          {loadingList ? (
            <p className="loading">Cargando...</p>
          ) : (
            <div className="table-wrapper">
              <table>
                <thead>
                  <tr>
                    <th>ID</th>
                    <th>Nombre</th>
                    <th>SKU</th>
                    <th>Precio</th>
                    <th>Stock</th>
                    <th>Categoría</th>
                  </tr>
                </thead>
                <tbody>
                  {products.length === 0 ? (
                    <tr>
                      <td colSpan={6} className="empty">Sin productos</td>
                    </tr>
                  ) : (
                    products.map((p) => (
                      <tr key={p.id}>
                        <td>{p.id}</td>
                        <td>{p.name}</td>
                        <td><code>{p.sku}</code></td>
                        <td>${p.price.toFixed(2)}</td>
                        <td>{p.stock}</td>
                        <td>{p.category}</td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          )}
        </section>
      </main>
    </div>
  );
}
