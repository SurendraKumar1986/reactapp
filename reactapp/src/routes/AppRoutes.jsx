import { Routes, Route, Navigate, Outlet } from "react-router-dom";
import { Suspense, lazy } from "react";
import Home from "../pages/Home";
import Contact from "../pages/Contact";
import About from "../pages/About";
import Product from "../features/products/Product";
import Header from "../routes/Header";
import Category from "../features/categories/Category";
import NotFound from "../pages/NotFound";
import Login from "../pages/Login";
// import ProtectedRoute from "./ProtectedRoute";

const Unauthorized = lazy(() => import("../pages/Unauthorized"));

// Layout for authenticated users
const MainLayout = () => {
  return (
    <>
      <Header />

      <main className="container-fluid mt-3">
        <Outlet />
      </main>
    </>
  );
};

const AppRoutes = () => {
  return (
    <>
      <div>
        <Routes>
          {/* Default route */}
          <Route path="/" element={<Navigate to="/login" replace />} />

          {/* Public route */}
          <Route path="/login" element={<Login />} />

          {/*  <Route element={<ProtectedRoute />}> */}
         
            <Route element={<MainLayout />}>
              <Route path="/home" element={<Home />} />
              <Route path="/category" element={<Category />} />
              <Route path="/product" element={<Product />} />
              <Route path="/contact" element={<Contact />} />
              <Route path="/about" element={<About />} />

              <Route
                path="/unauthorized"
                element={
                  <Suspense fallback={<div>Loading...</div>}>
                    <Unauthorized />
                  </Suspense>
                }
              />
            </Route>
             {/*  </Route> */}
         

          <Route path="*" element={<NotFound />} />
        </Routes>
      </div>
    </>
  );
};

export default AppRoutes;
