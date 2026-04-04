import type { AppProps } from "next/app";
import { Manrope } from "next/font/google";

import "maplibre-gl/dist/maplibre-gl.css";
import "@/styles/globals.css";

const manrope = Manrope({
  subsets: ["latin"],
  display: "swap"
});

export default function App({ Component, pageProps }: AppProps) {
  return (
    <div className={manrope.className}>
      <Component {...pageProps} />
    </div>
  );
}
