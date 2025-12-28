# PopBrowser

A simple applicaiton that will show a web browser window for a specific URI or
directory.

Useful for running web projects and being able to hang until the window is
closed, instead of launching them in the web browser and having no idea when the
browser tab is closed.

## Example use case (untested)

    tsc --listen &
    TSC_PID=$!
    PopBrowser ./htdocs
    # PopBrowser will run until the browser window is closed.
    kill -INT $TSC_PID

## License

> This program is free software: you can redistribute it and/or modify
> it under the terms of the GNU General Public License as published by
> the Free Software Foundation, either version 3 of the License, or
> (at your option) any later version.
>
> This program is distributed in the hope that it will be useful,
> but WITHOUT ANY WARRANTY; without even the implied warranty of
> MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
> GNU General Public License for more details.
>
> You should have received a copy of the GNU General Public License
> along with this program.  If not, see <https://www.gnu.org/licenses/>.

