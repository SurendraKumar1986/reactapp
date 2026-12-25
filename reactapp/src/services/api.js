const BASE_URL = "http://localhost:5145/gateway";

export const apiRequest = async (endpoint, options = {}) => {
  try {
    const response = await fetch(`${BASE_URL}${endpoint}`, {
      ...options,
      headers: {
        "Content-Type": "application/json",
        ...options.headers,
      },
    });

    if (response.status === 401) {
      window.location.href = "/unauthorized";
      throw new Error("Unauthorized Access");
    }

    if (!response.ok) {
      throw new Error(`API Error: ${response.status}`);
    }

    return await response.json();
  } catch (error) {
    throw new Error(error.message || "Something went wrong");
  }
};
