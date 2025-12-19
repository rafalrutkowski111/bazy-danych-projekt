import { useEffect, useState } from "react";
import "./App.css";

type DbType = "sql" | "postgres" | "mongo";

function App() {
  const [db, setDb] = useState<DbType>("sql");
  const [products, setProducts] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const loadProducts = () => {
    setLoading(true);
    setError(null);

    fetch(`/api/${db}/product`)
      .then(res => {
        if (!res.ok) throw new Error();
        return res.json();
      })
      .then(data => setProducts(data))
      .catch(() => setError("Failed to load products"))
      .finally(() => setLoading(false));
  };

  const addProduct = () => {
    setLoading(true);
    setError(null);

    fetch(`/api/${db}/product`, { method: "POST" })
      .then(res => {
        if (!res.ok) throw new Error();
        return loadProducts();
      })
      .catch(() => {
        setError("Failed to add product");
        setLoading(false);
      });
  };

  useEffect(() => {
    loadProducts();
    // eslint-disable-next-line
  }, [db]);

  return (
    <div className="container">
      <h2>Products</h2>

      <div className="actions">
        <button
          className={db === "sql" ? "active" : ""}
          onClick={() => setDb("sql")}
        >
          SQL Server
        </button>

        <button
          className={db === "postgres" ? "active" : ""}
          onClick={() => setDb("postgres")}
        >
          PostgreSQL
        </button>

        <button
          className={db === "mongo" ? "active" : ""}
          onClick={() => setDb("mongo")}
        >
          MongoDB
        </button>

        <button className="primary" onClick={addProduct} disabled={loading}>
          Add product
        </button>
      </div>

      {loading && <p className="loading">Loading...</p>}
      {error && <p className="error">{error}</p>}

      <table>
        <thead>
          <tr>
            <th>Name</th>
            <th>Price</th>
          </tr>
        </thead>
        <tbody>
          {products.map((p, i) => (
            <tr key={i}>
              <td>{p.name}</td>
              <td>{p.price}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default App;
